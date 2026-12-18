using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace CurexMind.API.Services
{
    public class ClinicalOrderSetService : IClinicalOrderSetService
    {
        private readonly ApplicationDbContext _context;

        public ClinicalOrderSetService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<ClinicalOrderSetResponse>> CreateOrderSetAsync(CreateClinicalOrderSetRequest request, CancellationToken cancellationToken = default)
        {
            var orderSet = new ClinicalOrderSet
            {
                Id = Guid.CreateVersion7(),
                Title = request.Title.Trim(),
                Specialty = request.Specialty.Trim(),
                Description = request.Description?.Trim(),
                DiagnosisIcd10Code = request.DiagnosisIcd10Code?.Trim().ToUpper(),
                DiagnosisName = request.DiagnosisName?.Trim(),
                CreatedByDoctorId = request.CreatedByDoctorId,
                IsGlobalTemplate = request.IsGlobalTemplate,
                IsActive = true
            };

            foreach (var item in request.Items)
            {
                orderSet.Items.Add(new ClinicalOrderSetItem
                {
                    Id = Guid.CreateVersion7(),
                    OrderSetId = orderSet.Id,
                    MedicationName = item.MedicationName.Trim(),
                    Form = item.Form,
                    Strength = item.Strength.Trim(),
                    Frequency = item.Frequency.Trim(),
                    Route = item.Route,
                    DurationDays = item.DurationDays > 0 ? item.DurationDays : 7,
                    Quantity = item.Quantity > 0 ? item.Quantity : 1,
                    InstructionsArabic = item.InstructionsArabic?.Trim() ?? "قرص حسب إرشادات الطبيب",
                    InstructionsEnglish = item.InstructionsEnglish?.Trim() ?? "Take as directed",
                    ClinicalNotes = item.ClinicalNotes?.Trim()
                });
            }

            await _context.Set<ClinicalOrderSet>().AddAsync(orderSet, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapToResponse(orderSet));
        }

        public async Task<Result<IReadOnlyList<ClinicalOrderSetResponse>>> GetOrderSetsAsync(string? specialty = null, Guid? doctorId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Set<ClinicalOrderSet>()
                .Include(o => o.CreatedByDoctor).ThenInclude(d => d!.User)
                .Include(o => o.Items)
                .Where(o => o.IsActive);

            if (!string.IsNullOrWhiteSpace(specialty))
            {
                query = query.Where(o => o.Specialty.ToLower() == specialty.Trim().ToLower() || o.Specialty == "General");
            }

            if (doctorId.HasValue)
            {
                query = query.Where(o => o.IsGlobalTemplate || o.CreatedByDoctorId == doctorId.Value);
            }
            else
            {
                query = query.Where(o => o.IsGlobalTemplate);
            }

            var sets = await query.OrderBy(o => o.Title).ToListAsync(cancellationToken);
            var responses = sets.Select(MapToResponse).ToList();

            return Result.Success<IReadOnlyList<ClinicalOrderSetResponse>>(responses);
        }

        public async Task<Result<ClinicalOrderSetResponse>> GetOrderSetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var orderSet = await _context.Set<ClinicalOrderSet>()
                .Include(o => o.CreatedByDoctor).ThenInclude(d => d!.User)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            if (orderSet == null)
            {
                return Result.Failure<ClinicalOrderSetResponse>(new Error("OrderSet.NotFound", "Clinical order set protocol not found", 404));
            }

            return Result.Success(MapToResponse(orderSet));
        }

        public async Task<Result<ApplyOrderSetResponse>> ApplyOrderSetToEncounterAsync(Guid encounterId, Guid orderSetId, CancellationToken cancellationToken = default)
        {
            var encounter = await _context.ClinicalEncounters
                .Include(e => e.Doctor)
                .FirstOrDefaultAsync(e => e.Id == encounterId, cancellationToken);

            if (encounter == null)
            {
                return Result.Failure<ApplyOrderSetResponse>(DoctorWorkflowErrors.EncounterNotFound);
            }

            var orderSet = await _context.Set<ClinicalOrderSet>()
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderSetId, cancellationToken);

            if (orderSet == null)
            {
                return Result.Failure<ApplyOrderSetResponse>(new Error("OrderSet.NotFound", "Clinical order set protocol not found", 404));
            }

            var prescriptionNumber = $"RX-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
            var prescription = new Prescription
            {
                Id = Guid.CreateVersion7(),
                PrescriptionNumber = prescriptionNumber,
                PatientId = encounter.PatientId,
                DoctorId = encounter.DoctorId,
                EncounterId = encounter.Id,
                IssueDate = DateTime.UtcNow,
                Notes = $"Applied Clinical Protocol: {orderSet.Title}"
            };

            foreach (var item in orderSet.Items)
            {
                prescription.Items.Add(new PrescriptionItem
                {
                    Id = Guid.CreateVersion7(),
                    PrescriptionId = prescription.Id,
                    MedicationName = item.MedicationName,
                    Form = item.Form,
                    Strength = item.Strength,
                    Frequency = item.Frequency,
                    Route = item.Route,
                    DurationDays = item.DurationDays,
                    Quantity = item.Quantity,
                    Instructions = $"{item.InstructionsArabic} | {item.InstructionsEnglish}"
                });
            }

            await _context.Prescriptions.AddAsync(prescription, cancellationToken);

            // If encounter doesn't have a primary diagnosis yet, populate from OrderSet
            if (string.IsNullOrWhiteSpace(encounter.PrimaryDiagnosisCode) && !string.IsNullOrWhiteSpace(orderSet.DiagnosisIcd10Code))
            {
                encounter.PrimaryDiagnosisCode = orderSet.DiagnosisIcd10Code;
                encounter.PrimaryDiagnosisName = orderSet.DiagnosisName;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new ApplyOrderSetResponse(
                EncounterId: encounter.Id,
                OrderSetId: orderSet.Id,
                OrderSetTitle: orderSet.Title,
                GeneratedPrescriptionId: prescription.Id,
                PrescriptionNumber: prescription.PrescriptionNumber,
                ItemsCount: prescription.Items.Count,
                AppliedAt: DateTime.UtcNow
            ));
        }

        private static ClinicalOrderSetResponse MapToResponse(ClinicalOrderSet set)
        {
            var items = set.Items.Select(i => new ClinicalOrderSetItemResponse(
                Id: i.Id,
                MedicationName: i.MedicationName,
                Form: i.Form,
                Strength: i.Strength,
                Frequency: i.Frequency,
                Route: i.Route,
                DurationDays: i.DurationDays,
                Quantity: i.Quantity,
                InstructionsArabic: i.InstructionsArabic,
                InstructionsEnglish: i.InstructionsEnglish,
                ClinicalNotes: i.ClinicalNotes
            )).ToList();

            return new ClinicalOrderSetResponse(
                Id: set.Id,
                Title: set.Title,
                Specialty: set.Specialty,
                Description: set.Description,
                DiagnosisIcd10Code: set.DiagnosisIcd10Code,
                DiagnosisName: set.DiagnosisName,
                CreatedByDoctorId: set.CreatedByDoctorId,
                CreatedByDoctorName: set.CreatedByDoctor?.FullName ?? set.CreatedByDoctor?.User?.FullName,
                IsGlobalTemplate: set.IsGlobalTemplate,
                IsActive: set.IsActive,
                Items: items
            );
        }
    }
}

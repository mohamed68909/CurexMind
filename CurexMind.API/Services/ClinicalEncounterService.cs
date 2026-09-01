using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class ClinicalEncounterService : IClinicalEncounterService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ClinicalEncounterService> _logger;

        public ClinicalEncounterService(
            ApplicationDbContext context,
            ILogger<ClinicalEncounterService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Clinical Encounters & SOAP

        public async Task<Result<ClinicalEncounterResponse>> CreateEncounterAsync(CreateClinicalEncounterRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.Include(p => p.User).FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);
            if (patient == null)
            {
                return Result.Failure<ClinicalEncounterResponse>(DoctorWorkflowErrors.PatientNotFound);
            }

            var doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);
            if (doctor == null)
            {
                return Result.Failure<ClinicalEncounterResponse>(DoctorWorkflowErrors.DoctorNotFound);
            }

            var clinic = await _context.Clinics.FirstOrDefaultAsync(c => c.Id == request.ClinicId, cancellationToken);
            if (clinic == null)
            {
                return Result.Failure<ClinicalEncounterResponse>(DoctorWorkflowErrors.ClinicNotFound);
            }

            var encounter = new ClinicalEncounter
            {
                Id = Guid.NewGuid(),
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                ClinicId = request.ClinicId,
                AppointmentId = request.AppointmentId,
                EncounterDate = DateTime.UtcNow,
                Status = EncounterStatus.InProgress,
                ChiefComplaint = request.ChiefComplaint.Trim(),
                HistoryOfPresentIllness = request.HistoryOfPresentIllness?.Trim(),
                PhysicalExamination = request.PhysicalExamination?.Trim(),
                DiagnosisNotes = request.DiagnosisNotes?.Trim(),
                PrimaryDiagnosisCode = request.PrimaryDiagnosisCode?.Trim(),
                PrimaryDiagnosisName = request.PrimaryDiagnosisName?.Trim(),
                FollowUpDate = request.FollowUpDate,
                FollowUpInstructions = request.FollowUpInstructions?.Trim(),
                IsSignedOff = false
            };

            if (request.SoapNote != null)
            {
                encounter.SoapNote = new EncounterSoapNote
                {
                    Id = Guid.NewGuid(),
                    EncounterId = encounter.Id,
                    Subjective = request.SoapNote.Subjective.Trim(),
                    Objective = request.SoapNote.Objective.Trim(),
                    Assessment = request.SoapNote.Assessment.Trim(),
                    Plan = request.SoapNote.Plan.Trim()
                };
            }

            await _context.ClinicalEncounters.AddAsync(encounter, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetEncounterByIdAsync(encounter.Id, cancellationToken);
        }

        public async Task<Result<ClinicalEncounterResponse>> UpdateEncounterAsync(Guid encounterId, UpdateClinicalEncounterRequest request, CancellationToken cancellationToken = default)
        {
            var encounter = await _context.ClinicalEncounters
                .Include(e => e.SoapNote)
                .FirstOrDefaultAsync(e => e.Id == encounterId, cancellationToken);

            if (encounter == null)
            {
                return Result.Failure<ClinicalEncounterResponse>(DoctorWorkflowErrors.EncounterNotFound);
            }

            if (encounter.IsSignedOff)
            {
                return Result.Failure<ClinicalEncounterResponse>(DoctorWorkflowErrors.CannotEditSignedOffEncounter);
            }

            encounter.ChiefComplaint = request.ChiefComplaint.Trim();
            encounter.HistoryOfPresentIllness = request.HistoryOfPresentIllness?.Trim();
            encounter.PhysicalExamination = request.PhysicalExamination?.Trim();
            encounter.DiagnosisNotes = request.DiagnosisNotes?.Trim();
            encounter.PrimaryDiagnosisCode = request.PrimaryDiagnosisCode?.Trim();
            encounter.PrimaryDiagnosisName = request.PrimaryDiagnosisName?.Trim();
            encounter.FollowUpDate = request.FollowUpDate;
            encounter.FollowUpInstructions = request.FollowUpInstructions?.Trim();

            if (request.SoapNote != null)
            {
                if (encounter.SoapNote == null)
                {
                    encounter.SoapNote = new EncounterSoapNote
                    {
                        Id = Guid.NewGuid(),
                        EncounterId = encounter.Id,
                        Subjective = request.SoapNote.Subjective.Trim(),
                        Objective = request.SoapNote.Objective.Trim(),
                        Assessment = request.SoapNote.Assessment.Trim(),
                        Plan = request.SoapNote.Plan.Trim()
                    };
                }
                else
                {
                    encounter.SoapNote.Subjective = request.SoapNote.Subjective.Trim();
                    encounter.SoapNote.Objective = request.SoapNote.Objective.Trim();
                    encounter.SoapNote.Assessment = request.SoapNote.Assessment.Trim();
                    encounter.SoapNote.Plan = request.SoapNote.Plan.Trim();
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetEncounterByIdAsync(encounterId, cancellationToken);
        }

        public async Task<Result<ClinicalEncounterResponse>> GetEncounterByIdAsync(Guid encounterId, CancellationToken cancellationToken = default)
        {
            var e = await _context.ClinicalEncounters
                .Include(e => e.Patient).ThenInclude(p => p!.User)
                .Include(e => e.Doctor).ThenInclude(d => d!.User)
                .Include(e => e.Clinic)
                .Include(e => e.SoapNote)
                .Include(e => e.SignedOffByDoctor)
                .Include(e => e.Addendums).ThenInclude(a => a.DoctorUser)
                .Include(e => e.Prescriptions).ThenInclude(p => p.Items)
                .Include(e => e.DiagnosticOrders).ThenInclude(d => d.Items)
                .FirstOrDefaultAsync(e => e.Id == encounterId, cancellationToken);

            if (e == null)
            {
                return Result.Failure<ClinicalEncounterResponse>(DoctorWorkflowErrors.EncounterNotFound);
            }

            var soapDto = e.SoapNote != null
                ? new SoapNoteDto(e.SoapNote.Subjective, e.SoapNote.Objective, e.SoapNote.Assessment, e.SoapNote.Plan)
                : null;

            var addendums = e.Addendums
                .OrderBy(a => a.AddedAt)
                .Select(a => new EncounterAddendumResponse(
                    a.Id,
                    a.EncounterId,
                    a.DoctorId,
                    a.DoctorUser?.FullName,
                    a.Note,
                    a.AddedAt
                ))
                .ToList();

            var prescriptions = e.Prescriptions
                .Select(p => MapPrescriptionToResponse(p, e.Patient?.User?.FullName, e.Doctor?.FullName ?? e.Doctor?.User?.FullName))
                .ToList();

            var diagnosticOrders = e.DiagnosticOrders
                .Select(d => MapDiagnosticOrderToResponse(d, e.Patient?.User?.FullName, e.Doctor?.FullName ?? e.Doctor?.User?.FullName))
                .ToList();

            return Result.Success(new ClinicalEncounterResponse(
                e.Id,
                e.PatientId,
                e.Patient?.User?.FullName ?? "Unknown",
                e.Patient?.MedicalRecordNumber ?? string.Empty,
                e.DoctorId,
                e.Doctor?.FullName ?? e.Doctor?.User?.FullName ?? "Unknown",
                e.ClinicId,
                e.Clinic?.Name ?? "Unknown",
                e.AppointmentId,
                e.EncounterDate,
                e.Status,
                e.ChiefComplaint,
                e.HistoryOfPresentIllness,
                e.PhysicalExamination,
                e.DiagnosisNotes,
                e.PrimaryDiagnosisCode,
                e.PrimaryDiagnosisName,
                soapDto,
                e.FollowUpDate,
                e.FollowUpInstructions,
                e.IsSignedOff,
                e.SignedOffAt,
                e.SignedOffByDoctor?.FullName,
                addendums,
                prescriptions,
                diagnosticOrders
            ));
        }

        public async Task<Result<ClinicalEncounterResponse>> SignOffEncounterAsync(Guid encounterId, string doctorUserId, SignOffEncounterRequest request, CancellationToken cancellationToken = default)
        {
            var encounter = await _context.ClinicalEncounters
                .FirstOrDefaultAsync(e => e.Id == encounterId, cancellationToken);

            if (encounter == null)
            {
                return Result.Failure<ClinicalEncounterResponse>(DoctorWorkflowErrors.EncounterNotFound);
            }

            if (encounter.IsSignedOff)
            {
                return Result.Failure<ClinicalEncounterResponse>(DoctorWorkflowErrors.EncounterAlreadySignedOff);
            }

            encounter.IsSignedOff = true;
            encounter.Status = EncounterStatus.SignedOff;
            encounter.SignedOffAt = DateTime.UtcNow;
            encounter.SignedOffByDoctorId = doctorUserId;

            if (!string.IsNullOrWhiteSpace(request.FinalNotes))
            {
                encounter.DiagnosisNotes = string.IsNullOrWhiteSpace(encounter.DiagnosisNotes)
                    ? request.FinalNotes.Trim()
                    : $"{encounter.DiagnosisNotes}\n[Sign-Off Note]: {request.FinalNotes.Trim()}";
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetEncounterByIdAsync(encounterId, cancellationToken);
        }

        public async Task<Result<EncounterAddendumResponse>> AddAddendumAsync(Guid encounterId, string doctorUserId, CreateEncounterAddendumRequest request, CancellationToken cancellationToken = default)
        {
            var encounter = await _context.ClinicalEncounters.FindAsync([encounterId], cancellationToken);
            if (encounter == null)
            {
                return Result.Failure<EncounterAddendumResponse>(DoctorWorkflowErrors.EncounterNotFound);
            }

            var doctorUser = await _context.Users.FindAsync([doctorUserId], cancellationToken);

            var addendum = new EncounterAddendum
            {
                Id = Guid.NewGuid(),
                EncounterId = encounterId,
                DoctorId = doctorUserId,
                Note = request.Note.Trim(),
                AddedAt = DateTime.UtcNow
            };

            await _context.EncounterAddendums.AddAsync(addendum, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new EncounterAddendumResponse(
                addendum.Id,
                addendum.EncounterId,
                addendum.DoctorId,
                doctorUser?.FullName,
                addendum.Note,
                addendum.AddedAt
            ));
        }

        #endregion

        #region E-Prescriptions & Allergy Safety Checks

        public async Task<Result<PrescriptionResponse>> CreatePrescriptionAsync(CreatePrescriptionRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .Include(p => p.Allergies)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<PrescriptionResponse>(DoctorWorkflowErrors.PatientNotFound);
            }

            var doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);
            if (doctor == null)
            {
                return Result.Failure<PrescriptionResponse>(DoctorWorkflowErrors.DoctorNotFound);
            }

            var prescription = new Prescription
            {
                Id = Guid.NewGuid(),
                PrescriptionNumber = $"RX-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(10000, 99999)}",
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                EncounterId = request.EncounterId,
                IssueDate = DateTime.UtcNow,
                Notes = request.Notes?.Trim(),
                IsCancelled = false
            };

            foreach (var itemReq in request.Items)
            {
                string? allergyWarning = null;

                // Check allergies against medication name
                foreach (var allergy in patient.Allergies)
                {
                    if (itemReq.MedicationName.Contains(allergy.Allergen, StringComparison.OrdinalIgnoreCase) ||
                        allergy.Allergen.Contains(itemReq.MedicationName, StringComparison.OrdinalIgnoreCase))
                    {
                        allergyWarning = $"⚠️ ALLERGY WARNING: Patient has a documented allergy to '{allergy.Allergen}' ({allergy.Severity}: {allergy.Reaction}).";
                        break;
                    }
                }

                var item = new PrescriptionItem
                {
                    Id = Guid.NewGuid(),
                    PrescriptionId = prescription.Id,
                    MedicationName = itemReq.MedicationName.Trim(),
                    Form = itemReq.Form,
                    Strength = itemReq.Strength.Trim(),
                    Frequency = itemReq.Frequency.Trim(),
                    Route = itemReq.Route,
                    DurationDays = itemReq.DurationDays,
                    Quantity = itemReq.Quantity,
                    Instructions = itemReq.Instructions?.Trim(),
                    AllergyWarning = allergyWarning
                };

                prescription.Items.Add(item);
            }

            await _context.Prescriptions.AddAsync(prescription, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapPrescriptionToResponse(prescription, patient.User?.FullName, doctor.FullName ?? doctor.User?.FullName));
        }

        public async Task<Result<PrescriptionResponse>> GetPrescriptionByIdAsync(Guid prescriptionId, CancellationToken cancellationToken = default)
        {
            var p = await _context.Prescriptions
                .Include(p => p.Patient).ThenInclude(pt => pt!.User)
                .Include(p => p.Doctor).ThenInclude(d => d!.User)
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.Id == prescriptionId, cancellationToken);

            if (p == null)
            {
                return Result.Failure<PrescriptionResponse>(DoctorWorkflowErrors.PrescriptionNotFound);
            }

            return Result.Success(MapPrescriptionToResponse(p, p.Patient?.User?.FullName, p.Doctor?.FullName ?? p.Doctor?.User?.FullName));
        }

        public async Task<Result<IReadOnlyList<PrescriptionResponse>>> GetPrescriptionsByPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var prescriptions = await _context.Prescriptions
                .Where(p => p.PatientId == patientId)
                .Include(p => p.Patient).ThenInclude(pt => pt!.User)
                .Include(p => p.Doctor).ThenInclude(d => d!.User)
                .Include(p => p.Items)
                .OrderByDescending(p => p.IssueDate)
                .ToListAsync(cancellationToken);

            var list = prescriptions.Select(p => MapPrescriptionToResponse(p, p.Patient?.User?.FullName, p.Doctor?.FullName ?? p.Doctor?.User?.FullName)).ToList();
            return Result.Success<IReadOnlyList<PrescriptionResponse>>(list);
        }

        #endregion

        #region Diagnostic Orders (Labs / Radiology)

        public async Task<Result<DiagnosticOrderResponse>> CreateDiagnosticOrderAsync(CreateDiagnosticOrderRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.Include(p => p.User).FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);
            if (patient == null)
            {
                return Result.Failure<DiagnosticOrderResponse>(DoctorWorkflowErrors.PatientNotFound);
            }

            var doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);
            if (doctor == null)
            {
                return Result.Failure<DiagnosticOrderResponse>(DoctorWorkflowErrors.DoctorNotFound);
            }

            var order = new DiagnosticOrder
            {
                Id = Guid.NewGuid(),
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(10000, 99999)}",
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                EncounterId = request.EncounterId,
                OrderType = request.OrderType,
                Priority = request.Priority,
                Status = DiagnosticOrderStatus.Ordered,
                ClinicalIndication = request.ClinicalIndication.Trim(),
                OrderedDate = DateTime.UtcNow,
                Notes = request.Notes?.Trim()
            };

            foreach (var itemReq in request.Items)
            {
                var item = new DiagnosticOrderItem
                {
                    Id = Guid.NewGuid(),
                    DiagnosticOrderId = order.Id,
                    TestCode = itemReq.TestCode.Trim(),
                    TestName = itemReq.TestName.Trim(),
                    Status = DiagnosticOrderStatus.Ordered,
                    Notes = itemReq.Notes?.Trim()
                };
                order.Items.Add(item);
            }

            await _context.DiagnosticOrders.AddAsync(order, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapDiagnosticOrderToResponse(order, patient.User?.FullName, doctor.FullName ?? doctor.User?.FullName));
        }

        public async Task<Result<DiagnosticOrderResponse>> GetDiagnosticOrderByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            var order = await _context.DiagnosticOrders
                .Include(o => o.Patient).ThenInclude(p => p!.User)
                .Include(o => o.Doctor).ThenInclude(d => d!.User)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

            if (order == null)
            {
                return Result.Failure<DiagnosticOrderResponse>(DoctorWorkflowErrors.DiagnosticOrderNotFound);
            }

            return Result.Success(MapDiagnosticOrderToResponse(order, order.Patient?.User?.FullName, order.Doctor?.FullName ?? order.Doctor?.User?.FullName));
        }

        public async Task<Result<DiagnosticOrderItemResponse>> UpdateDiagnosticOrderItemAsync(Guid orderId, Guid itemId, UpdateDiagnosticOrderItemRequest request, CancellationToken cancellationToken = default)
        {
            var item = await _context.DiagnosticOrderItems
                .FirstOrDefaultAsync(i => i.Id == itemId && i.DiagnosticOrderId == orderId, cancellationToken);

            if (item == null)
            {
                return Result.Failure<DiagnosticOrderItemResponse>(DoctorWorkflowErrors.DiagnosticOrderNotFound);
            }

            item.Status = request.Status;
            if (request.ResultSummary != null) item.ResultSummary = request.ResultSummary.Trim();
            if (request.Notes != null) item.Notes = request.Notes.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new DiagnosticOrderItemResponse(
                item.Id,
                item.TestCode,
                item.TestName,
                item.Status,
                item.ResultSummary,
                item.Notes
            ));
        }

        public async Task<Result<IReadOnlyList<DiagnosticOrderResponse>>> GetDiagnosticOrdersByPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var orders = await _context.DiagnosticOrders
                .Where(o => o.PatientId == patientId)
                .Include(o => o.Patient).ThenInclude(p => p!.User)
                .Include(o => o.Doctor).ThenInclude(d => d!.User)
                .Include(o => o.Items)
                .OrderByDescending(o => o.OrderedDate)
                .ToListAsync(cancellationToken);

            var list = orders.Select(o => MapDiagnosticOrderToResponse(o, o.Patient?.User?.FullName, o.Doctor?.FullName ?? o.Doctor?.User?.FullName)).ToList();
            return Result.Success<IReadOnlyList<DiagnosticOrderResponse>>(list);
        }

        #endregion

        #region Patient Longitudinal Medical Timeline

        public async Task<Result<IReadOnlyList<EncounterTimelineItemResponse>>> GetPatientTimelineAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<EncounterTimelineItemResponse>>(DoctorWorkflowErrors.PatientNotFound);
            }

            var encounters = await _context.ClinicalEncounters
                .Where(e => e.PatientId == patientId)
                .Include(e => e.Doctor).ThenInclude(d => d!.User)
                .Include(e => e.Clinic)
                .Include(e => e.Prescriptions)
                .Include(e => e.DiagnosticOrders)
                .OrderByDescending(e => e.EncounterDate)
                .ToListAsync(cancellationToken);

            var timeline = encounters.Select(e => new EncounterTimelineItemResponse(
                e.Id,
                e.EncounterDate,
                e.Doctor?.FullName ?? e.Doctor?.User?.FullName ?? "Unknown",
                e.Clinic?.Name ?? "Unknown",
                e.ChiefComplaint,
                e.PrimaryDiagnosisCode,
                e.PrimaryDiagnosisName,
                e.IsSignedOff,
                e.Prescriptions.Count,
                e.DiagnosticOrders.Count
            )).ToList();

            return Result.Success<IReadOnlyList<EncounterTimelineItemResponse>>(timeline);
        }

        #endregion

        #region Helpers

        private static PrescriptionResponse MapPrescriptionToResponse(Prescription p, string? patientName, string? doctorName)
        {
            return new PrescriptionResponse(
                p.Id,
                p.PrescriptionNumber,
                p.PatientId,
                patientName,
                p.DoctorId,
                doctorName,
                p.EncounterId,
                p.IssueDate,
                p.Notes,
                p.IsCancelled,
                p.Items.Select(i => new PrescriptionItemResponse(
                    i.Id,
                    i.MedicationName,
                    i.Form,
                    i.Strength,
                    i.Frequency,
                    i.Route,
                    i.DurationDays,
                    i.Quantity,
                    i.Instructions,
                    i.AllergyWarning
                )).ToList()
            );
        }

        private static DiagnosticOrderResponse MapDiagnosticOrderToResponse(DiagnosticOrder d, string? patientName, string? doctorName)
        {
            return new DiagnosticOrderResponse(
                d.Id,
                d.OrderNumber,
                d.PatientId,
                patientName,
                d.DoctorId,
                doctorName,
                d.EncounterId,
                d.OrderType,
                d.Priority,
                d.Status,
                d.ClinicalIndication,
                d.OrderedDate,
                d.Notes,
                d.Items.Select(i => new DiagnosticOrderItemResponse(
                    i.Id,
                    i.TestCode,
                    i.TestName,
                    i.Status,
                    i.ResultSummary,
                    i.Notes
                )).ToList()
            );
        }

        #endregion
    }
}

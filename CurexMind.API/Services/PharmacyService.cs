using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Pharmacy;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class PharmacyService : IPharmacyService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PharmacyService> _logger;

        public PharmacyService(
            ApplicationDbContext context,
            ILogger<PharmacyService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Master Catalog, Batches & Low-Stock Alerts

        public async Task<Result<MedicationCatalogItemResponse>> CreateMedicationAsync(CreateMedicationCatalogItemRequest request, CancellationToken cancellationToken = default)
        {
            var item = new MedicationCatalogItem
            {
                Id = Guid.CreateVersion7(),
                TradeName = request.TradeName.Trim(),
                GenericName = request.GenericName.Trim(),
                AtcCode = request.AtcCode?.Trim(),
                DosageForm = request.DosageForm,
                Strength = request.Strength.Trim(),
                Route = request.Route.Trim(),
                ScheduleClass = request.ScheduleClass,
                UnitPriceEGP = request.UnitPriceEGP,
                ReorderThreshold = request.ReorderThreshold,
                IsActive = true
            };

            await _context.MedicationCatalogItems.AddAsync(item, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapCatalogItemToResponse(item, 0));
        }

        public async Task<Result<IReadOnlyList<MedicationCatalogItemResponse>>> GetMedicationsAsync(string? searchTerm = null, bool lowStockOnly = false, CancellationToken cancellationToken = default)
        {
            var query = _context.MedicationCatalogItems
                .Include(m => m.Batches)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(m => m.TradeName.ToLower().Contains(term) || m.GenericName.ToLower().Contains(term) || (m.AtcCode != null && m.AtcCode.ToLower().Contains(term)));
            }

            var items = await query.ToListAsync(cancellationToken);
            var now = DateTime.UtcNow;

            var responseList = items.Select(m =>
            {
                var stock = m.Batches.Where(b => b.ExpiryDate > now).Sum(b => b.QuantityAvailable);
                return MapCatalogItemToResponse(m, stock);
            }).ToList();

            if (lowStockOnly)
            {
                responseList = responseList.Where(r => r.IsLowStock).ToList();
            }

            return Result.Success<IReadOnlyList<MedicationCatalogItemResponse>>(responseList);
        }

        public async Task<Result<MedicationCatalogItemResponse>> GetMedicationByIdAsync(Guid medicationId, CancellationToken cancellationToken = default)
        {
            var item = await _context.MedicationCatalogItems
                .Include(m => m.Batches)
                .FirstOrDefaultAsync(m => m.Id == medicationId, cancellationToken);

            if (item == null)
            {
                return Result.Failure<MedicationCatalogItemResponse>(PharmacyErrors.MedicationNotFound);
            }

            var stock = item.Batches.Where(b => b.ExpiryDate > DateTime.UtcNow).Sum(b => b.QuantityAvailable);
            return Result.Success(MapCatalogItemToResponse(item, stock));
        }

        public async Task<Result<MedicationInventoryBatchResponse>> ReplenishBatchAsync(ReplenishInventoryBatchRequest request, CancellationToken cancellationToken = default)
        {
            var med = await _context.MedicationCatalogItems.FindAsync([request.MedicationCatalogItemId], cancellationToken);
            if (med == null)
            {
                return Result.Failure<MedicationInventoryBatchResponse>(PharmacyErrors.MedicationNotFound);
            }

            var batch = new MedicationInventoryBatch
            {
                Id = Guid.CreateVersion7(),
                MedicationCatalogItemId = request.MedicationCatalogItemId,
                ClinicId = request.ClinicId,
                BatchNumber = request.BatchNumber.Trim(),
                ExpiryDate = request.ExpiryDate,
                QuantityReceived = request.Quantity,
                QuantityAvailable = request.Quantity,
                UnitCostEGP = request.UnitCostEGP
            };

            await _context.MedicationInventoryBatches.AddAsync(batch, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new MedicationInventoryBatchResponse(
                Id: batch.Id,
                MedicationCatalogItemId: batch.MedicationCatalogItemId,
                MedicationTradeName: med.TradeName,
                ClinicId: batch.ClinicId,
                BatchNumber: batch.BatchNumber,
                ExpiryDate: batch.ExpiryDate,
                QuantityReceived: batch.QuantityReceived,
                QuantityAvailable: batch.QuantityAvailable,
                UnitCostEGP: batch.UnitCostEGP,
                IsExpired: batch.ExpiryDate <= DateTime.UtcNow
            ));
        }

        public async Task<Result<IReadOnlyList<MedicationInventoryBatchResponse>>> GetMedicationBatchesAsync(Guid medicationId, CancellationToken cancellationToken = default)
        {
            var med = await _context.MedicationCatalogItems.FindAsync([medicationId], cancellationToken);
            if (med == null)
            {
                return Result.Failure<IReadOnlyList<MedicationInventoryBatchResponse>>(PharmacyErrors.MedicationNotFound);
            }

            var batches = await _context.MedicationInventoryBatches
                .Where(b => b.MedicationCatalogItemId == medicationId)
                .OrderBy(b => b.ExpiryDate) // FIFO ordering
                .ToListAsync(cancellationToken);

            var list = batches.Select(b => new MedicationInventoryBatchResponse(
                Id: b.Id,
                MedicationCatalogItemId: b.MedicationCatalogItemId,
                MedicationTradeName: med.TradeName,
                ClinicId: b.ClinicId,
                BatchNumber: b.BatchNumber,
                ExpiryDate: b.ExpiryDate,
                QuantityReceived: b.QuantityReceived,
                QuantityAvailable: b.QuantityAvailable,
                UnitCostEGP: b.UnitCostEGP,
                IsExpired: b.ExpiryDate <= DateTime.UtcNow
            )).ToList();

            return Result.Success<IReadOnlyList<MedicationInventoryBatchResponse>>(list);
        }

        #endregion

        #region Drug-Drug Interaction (DDI) & Patient Allergy Cross-Check

        public async Task<Result<InteractionCheckResponse>> CheckInteractionsAsync(Guid prescriptionId, CancellationToken cancellationToken = default)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Items)
                .Include(p => p.Patient).ThenInclude(pt => pt!.Allergies)
                .FirstOrDefaultAsync(p => p.Id == prescriptionId, cancellationToken);

            if (prescription == null)
            {
                return Result.Failure<InteractionCheckResponse>(PharmacyErrors.PrescriptionNotFound);
            }

            var prescribedNames = prescription.Items
                .Select(i => i.MedicationName.ToLowerInvariant())
                .ToList();

            var interactions = new List<DrugInteractionWarningDto>();
            var allergyAlerts = new List<AllergyWarningDto>();

            // Known Clinical DDI Pairs
            CheckDdiPair(prescribedNames, "warfarin", "aspirin", DdiSeverity.Major, "Concurrent use increases major gastrointestinal bleeding risk.", "Monitor INR closely or consider gastroprotective agent.", interactions);
            CheckDdiPair(prescribedNames, "warfarin", "ibuprofen", DdiSeverity.Major, "NSAIDs inhibit platelet aggregation and increase bleeding risk with Warfarin.", "Avoid NSAID or use Paracetamol for analgesia.", interactions);
            CheckDdiPair(prescribedNames, "clopidogrel", "omeprazole", DdiSeverity.Moderate, "Omeprazole inhibits CYP2C19, reducing antiplatelet efficacy of Clopidogrel.", "Consider Pantoprazole as alternative PPI.", interactions);
            CheckDdiPair(prescribedNames, "methotrexate", "ibuprofen", DdiSeverity.Contraindicated, "NSAIDs decrease renal clearance of Methotrexate leading to severe toxicity.", "Co-administration contraindicated.", interactions);
            CheckDdiPair(prescribedNames, "sildenafil", "nitroglycerin", DdiSeverity.Contraindicated, "Severe profound hypotension and cardiovascular collapse risk.", "Co-administration strictly contraindicated.", interactions);

            // Allergy Cross-Checking
            var patientAllergies = prescription.Patient?.Allergies?.ToList() ?? new List<PatientAllergy>();
            foreach (var allergy in patientAllergies)
            {
                var allergenLower = (allergy.Allergen ?? string.Empty).ToLowerInvariant();

                if (allergenLower.Contains("penicillin") || allergenLower.Contains("بنسلين"))
                {
                    var betaLactams = prescribedNames.Where(n => n.Contains("amoxicillin") || n.Contains("augmentin") || n.Contains("ampicillin") || n.Contains("amoxil")).ToList();
                    foreach (var drug in betaLactams)
                    {
                        allergyAlerts.Add(new AllergyWarningDto(allergy.Allergen, drug, "Severe Anaphylaxis / Cross-reactivity", "High Risk"));
                    }
                }
                else if (allergenLower.Contains("sulfa") || allergenLower.Contains("سلفا"))
                {
                    var sulfaDrugs = prescribedNames.Where(n => n.Contains("sulfamethoxazole") || n.Contains("bactrim") || n.Contains("septrin")).ToList();
                    foreach (var drug in sulfaDrugs)
                    {
                        allergyAlerts.Add(new AllergyWarningDto(allergy.Allergen, drug, "Cutaneous / Stevens-Johnson Syndrome Risk", "High Risk"));
                    }
                }
                else if (allergenLower.Contains("aspirin") || allergenLower.Contains("nsaid"))
                {
                    var nsaids = prescribedNames.Where(n => n.Contains("aspirin") || n.Contains("ibuprofen") || n.Contains("diclofenac") || n.Contains("voltaren")).ToList();
                    foreach (var drug in nsaids)
                    {
                        allergyAlerts.Add(new AllergyWarningDto(allergy.Allergen, drug, "Bronchospasm / Angioedema Risk", "Moderate-High Risk"));
                    }
                }
            }

            var hasContra = interactions.Any(i => i.Severity == DdiSeverity.Contraindicated) || allergyAlerts.Any();
            var hasMajor = interactions.Any(i => i.Severity == DdiSeverity.Major);

            return Result.Success(new InteractionCheckResponse(
                PrescriptionId: prescriptionId,
                HasContraindications: hasContra,
                HasMajorInteractions: hasMajor,
                HasAllergyAlerts: allergyAlerts.Any(),
                Interactions: interactions,
                AllergyAlerts: allergyAlerts
            ));
        }

        private static void CheckDdiPair(List<string> drugList, string drugA, string drugB, DdiSeverity severity, string desc, string action, List<DrugInteractionWarningDto> list)
        {
            var matchA = drugList.FirstOrDefault(d => d.Contains(drugA));
            var matchB = drugList.FirstOrDefault(d => d.Contains(drugB));

            if (matchA != null && matchB != null && matchA != matchB)
            {
                list.Add(new DrugInteractionWarningDto(matchA, matchB, severity, desc, action));
            }
        }

        #endregion

        #region Prescription Dispensing & Atomic FIFO Stock Allocation

        public async Task<Result<PrescriptionDispenseOrderResponse>> DispensePrescriptionAsync(Guid prescriptionId, string pharmacistUserId, DispensePrescriptionRequest request, CancellationToken cancellationToken = default)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Items)
                .Include(p => p.Patient).ThenInclude(pt => pt!.User)
                .Include(p => p.Doctor).ThenInclude(d => d!.User)
                .FirstOrDefaultAsync(p => p.Id == prescriptionId, cancellationToken);

            if (prescription == null)
            {
                return Result.Failure<PrescriptionDispenseOrderResponse>(PharmacyErrors.PrescriptionNotFound);
            }

            var pharmacist = await _context.Users.FindAsync([pharmacistUserId], cancellationToken);
            ApplicationUser? witness = null;
            if (!string.IsNullOrWhiteSpace(request.WitnessUserId))
            {
                witness = await _context.Users.FindAsync([request.WitnessUserId], cancellationToken);
            }

            var dispenseOrder = new PrescriptionDispenseOrder
            {
                Id = Guid.CreateVersion7(),
                PrescriptionId = prescriptionId,
                PatientId = prescription.PatientId,
                PharmacistUserId = pharmacistUserId,
                WitnessUserId = request.WitnessUserId,
                DispenseStatus = DispenseStatus.Dispensed,
                DispensedAt = DateTime.UtcNow,
                DispenseNotes = request.DispenseNotes?.Trim(),
                TotalCostEGP = 0
            };

            var dispensedItemsList = new List<PrescriptionDispenseItemResponse>();
            var now = DateTime.UtcNow;

            foreach (var itemReq in request.Items)
            {
                var med = await _context.MedicationCatalogItems
                    .Include(m => m.Batches)
                    .FirstOrDefaultAsync(m => m.Id == itemReq.MedicationCatalogItemId, cancellationToken);

                if (med == null)
                {
                    return Result.Failure<PrescriptionDispenseOrderResponse>(PharmacyErrors.MedicationNotFound);
                }

                // Controlled Substance Dual-Signoff Check
                if (med.ScheduleClass == MedicationScheduleClass.ControlledScheduleII || med.ScheduleClass == MedicationScheduleClass.ControlledScheduleIII)
                {
                    if (string.IsNullOrWhiteSpace(request.WitnessUserId))
                    {
                        return Result.Failure<PrescriptionDispenseOrderResponse>(PharmacyErrors.ControlledSubstanceWitnessRequired);
                    }

                    // Record in Controlled Substance Log
                    var narcoticLog = new ControlledSubstanceLog
                    {
                        Id = Guid.NewGuid(),
                        PrescriptionId = prescriptionId,
                        MedicationCatalogItemId = med.Id,
                        QuantityDispensed = itemReq.QuantityToDispense,
                        OrderingDoctorId = prescription.DoctorId,
                        DispensingPharmacistId = pharmacistUserId,
                        WitnessStaffId = request.WitnessUserId,
                        PatientId = prescription.PatientId,
                        DispensedAt = DateTime.UtcNow,
                        Notes = $"Dispensed {itemReq.QuantityToDispense} units under dual verification."
                    };
                    await _context.ControlledSubstanceLogs.AddAsync(narcoticLog, cancellationToken);
                }

                // FIFO Inventory Allocation
                var activeBatches = med.Batches
                    .Where(b => b.QuantityAvailable > 0 && b.ExpiryDate > now)
                    .OrderBy(b => b.ExpiryDate) // Earliest expiry first
                    .ToList();

                var totalAvailable = activeBatches.Sum(b => b.QuantityAvailable);
                if (totalAvailable < itemReq.QuantityToDispense)
                {
                    return Result.Failure<PrescriptionDispenseOrderResponse>(PharmacyErrors.InsufficientStock);
                }

                int remainingToDeduct = itemReq.QuantityToDispense;
                foreach (var batch in activeBatches)
                {
                    if (remainingToDeduct <= 0) break;

                    int deductFromBatch = Math.Min(batch.QuantityAvailable, remainingToDeduct);
                    batch.QuantityAvailable -= deductFromBatch;
                    remainingToDeduct -= deductFromBatch;

                    var dispenseItem = new PrescriptionDispenseItem
                    {
                        Id = Guid.NewGuid(),
                        PrescriptionDispenseOrderId = dispenseOrder.Id,
                        PrescriptionItemId = itemReq.PrescriptionItemId,
                        MedicationCatalogItemId = med.Id,
                        BatchId = batch.Id,
                        QuantityDispensed = deductFromBatch,
                        UnitPriceEGP = med.UnitPriceEGP,
                        InstructionsArabic = itemReq.InstructionsArabic?.Trim() ?? "قرص مرتين يومياً بعد الأكل",
                        InstructionsEnglish = itemReq.InstructionsEnglish?.Trim() ?? "Take 1 unit as directed"
                    };

                    dispenseOrder.Items.Add(dispenseItem);
                    dispenseOrder.TotalCostEGP += deductFromBatch * med.UnitPriceEGP;

                    dispensedItemsList.Add(new PrescriptionDispenseItemResponse(
                        Id: dispenseItem.Id,
                        MedicationCatalogItemId: med.Id,
                        TradeName: med.TradeName,
                        GenericName: med.GenericName,
                        Strength: med.Strength,
                        BatchNumber: batch.BatchNumber,
                        QuantityDispensed: deductFromBatch,
                        UnitPriceEGP: med.UnitPriceEGP,
                        TotalPriceEGP: deductFromBatch * med.UnitPriceEGP,
                        InstructionsArabic: dispenseItem.InstructionsArabic,
                        InstructionsEnglish: dispenseItem.InstructionsEnglish
                    ));
                }
            }

            await _context.PrescriptionDispenseOrders.AddAsync(dispenseOrder, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PrescriptionDispenseOrderResponse(
                Id: dispenseOrder.Id,
                PrescriptionId: prescriptionId,
                PatientId: prescription.PatientId,
                PatientName: prescription.Patient?.User?.FullName ?? "Unknown Patient",
                MedicalRecordNumber: prescription.Patient?.MedicalRecordNumber ?? string.Empty,
                PharmacistName: pharmacist?.FullName,
                WitnessName: witness?.FullName,
                DispenseStatus: dispenseOrder.DispenseStatus,
                TotalCostEGP: dispenseOrder.TotalCostEGP,
                DispensedAt: dispenseOrder.DispensedAt,
                DispenseNotes: dispenseOrder.DispenseNotes,
                Items: dispensedItemsList
            ));
        }

        public async Task<Result<PrescriptionDispenseOrderResponse>> GetDispenseOrderByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            var order = await _context.PrescriptionDispenseOrders
                .Include(o => o.Patient).ThenInclude(p => p!.User)
                .Include(o => o.PharmacistUser)
                .Include(o => o.WitnessUser)
                .Include(o => o.Items).ThenInclude(i => i.MedicationCatalogItem)
                .Include(o => o.Items).ThenInclude(i => i.Batch)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

            if (order == null)
            {
                return Result.Failure<PrescriptionDispenseOrderResponse>(PharmacyErrors.DispenseOrderNotFound);
            }

            var itemsList = order.Items.Select(i => new PrescriptionDispenseItemResponse(
                Id: i.Id,
                MedicationCatalogItemId: i.MedicationCatalogItemId,
                TradeName: i.MedicationCatalogItem?.TradeName ?? "Unknown",
                GenericName: i.MedicationCatalogItem?.GenericName ?? string.Empty,
                Strength: i.MedicationCatalogItem?.Strength ?? string.Empty,
                BatchNumber: i.Batch?.BatchNumber,
                QuantityDispensed: i.QuantityDispensed,
                UnitPriceEGP: i.UnitPriceEGP,
                TotalPriceEGP: i.QuantityDispensed * i.UnitPriceEGP,
                InstructionsArabic: i.InstructionsArabic,
                InstructionsEnglish: i.InstructionsEnglish
            )).ToList();

            return Result.Success(new PrescriptionDispenseOrderResponse(
                Id: order.Id,
                PrescriptionId: order.PrescriptionId,
                PatientId: order.PatientId,
                PatientName: order.Patient?.User?.FullName ?? "Unknown",
                MedicalRecordNumber: order.Patient?.MedicalRecordNumber ?? string.Empty,
                PharmacistName: order.PharmacistUser?.FullName,
                WitnessName: order.WitnessUser?.FullName,
                DispenseStatus: order.DispenseStatus,
                TotalCostEGP: order.TotalCostEGP,
                DispensedAt: order.DispensedAt,
                DispenseNotes: order.DispenseNotes,
                Items: itemsList
            ));
        }

        #endregion

        #region Controlled Substance Narcotic Register & Dual Signoff

        public async Task<Result<IReadOnlyList<ControlledSubstanceLogResponse>>> GetControlledSubstanceLogsAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
        {
            var query = _context.ControlledSubstanceLogs
                .Include(l => l.MedicationCatalogItem)
                .Include(l => l.OrderingDoctor).ThenInclude(d => d!.User)
                .Include(l => l.DispensingPharmacist)
                .Include(l => l.WitnessStaff)
                .Include(l => l.Patient).ThenInclude(p => p!.User)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(l => l.DispensedAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(l => l.DispensedAt <= toDate.Value);
            }

            var logs = await query.OrderByDescending(l => l.DispensedAt).ToListAsync(cancellationToken);

            var list = logs.Select(l => new ControlledSubstanceLogResponse(
                Id: l.Id,
                PrescriptionId: l.PrescriptionId,
                MedicationCatalogItemId: l.MedicationCatalogItemId,
                MedicationTradeName: l.MedicationCatalogItem?.TradeName ?? "Unknown",
                GenericName: l.MedicationCatalogItem?.GenericName ?? string.Empty,
                QuantityDispensed: l.QuantityDispensed,
                OrderingDoctorName: l.OrderingDoctor?.FullName ?? l.OrderingDoctor?.User?.FullName ?? "Staff Doctor",
                DispensingPharmacistName: l.DispensingPharmacist?.FullName ?? "Staff Pharmacist",
                WitnessStaffName: l.WitnessStaff?.FullName ?? "Staff Witness",
                PatientName: l.Patient?.User?.FullName ?? "Unknown Patient",
                MedicalRecordNumber: l.Patient?.MedicalRecordNumber ?? string.Empty,
                DispensedAt: l.DispensedAt,
                Notes: l.Notes
            )).ToList();

            return Result.Success<IReadOnlyList<ControlledSubstanceLogResponse>>(list);
        }

        #endregion

        #region Bilingual Printable Dispensing Labels

        public async Task<Result<IReadOnlyList<PharmacyDispensingLabelDto>>> GenerateDispensingLabelsAsync(Guid dispenseOrderId, CancellationToken cancellationToken = default)
        {
            var order = await _context.PrescriptionDispenseOrders
                .Include(o => o.Patient).ThenInclude(p => p!.User)
                .Include(o => o.PharmacistUser)
                .Include(o => o.Items).ThenInclude(i => i.MedicationCatalogItem)
                .Include(o => o.Items).ThenInclude(i => i.Batch)
                .FirstOrDefaultAsync(o => o.Id == dispenseOrderId, cancellationToken);

            if (order == null)
            {
                return Result.Failure<IReadOnlyList<PharmacyDispensingLabelDto>>(PharmacyErrors.DispenseOrderNotFound);
            }

            var patientName = order.Patient?.User?.FullName ?? "Unknown Patient";
            var mrn = order.Patient?.MedicalRecordNumber ?? "-";
            var pharmacistName = order.PharmacistUser?.FullName ?? "Clinical Pharmacist";
            var dispensedDate = order.DispensedAt ?? DateTime.UtcNow;

            var labels = order.Items.Select(item =>
            {
                var med = item.MedicationCatalogItem;
                var batch = item.Batch;
                var instAr = item.InstructionsArabic ?? "قرص مرتين يومياً بعد الأكل";
                var instEn = item.InstructionsEnglish ?? "Take 1 unit twice daily after meals";
                var warnAr = "يحفظ بعيداً عن متناول الأطفال وفي درجة حرارة الغرفة";
                var warnEn = "Keep out of reach of children. Store below 25°C.";

                var html = $@"
<div style='border:2px dashed #0056b3; padding:12px; width:360px; font-family:Arial, sans-serif; font-size:12px; line-height:1.4;'>
  <div style='text-align:center; font-weight:bold; border-bottom:1px solid #0056b3; padding-bottom:4px;'>
    🏥 صيدلية مستشفى كيوريكس مايند | CurexMind Pharmacy
  </div>
  <div style='margin-top:6px;'>
    <strong>المريض / Patient:</strong> {patientName} (MRN: {mrn})<br/>
    <strong>الدواء / Drug:</strong> <span style='font-size:14px; font-weight:bold; color:#0056b3;'>{med?.TradeName}</span> ({med?.Strength})<br/>
    <strong>الاسم العلمي:</strong> {med?.GenericName} | <strong>الكمية:</strong> {item.QuantityDispensed} {med?.DosageForm}<br/>
    <strong>التشغيلة / Batch:</strong> {batch?.BatchNumber ?? "-"} | <strong>انتهاء / Exp:</strong> {batch?.ExpiryDate:MM/yyyy}
  </div>
  <div style='background-color:#f0f8ff; border:1px solid #cce5ff; padding:6px; margin:6px 0;'>
    <div style='direction:rtl; text-align:right; font-weight:bold;'>📌 {instAr}</div>
    <div style='direction:ltr; text-align:left; font-style:italic;'>📌 {instEn}</div>
  </div>
  <div style='font-size:10px; color:#555;'>
    ⚠️ {warnAr}<br/>
    ⚠️ {warnEn}
  </div>
  <div style='margin-top:6px; font-size:10px; border-top:1px dotted #ccc; padding-top:4px;'>
    <strong>الصيدلي:</strong> {pharmacistName} | <strong>التاريخ:</strong> {dispensedDate:yyyy-MM-dd}
  </div>
</div>";

                return new PharmacyDispensingLabelDto(
                    PatientName: patientName,
                    MedicalRecordNumber: mrn,
                    MedicationTradeName: med?.TradeName ?? "Unknown",
                    GenericName: med?.GenericName ?? string.Empty,
                    Strength: med?.Strength ?? string.Empty,
                    DosageForm: med?.DosageForm.ToString() ?? "Unit",
                    QuantityDispensed: item.QuantityDispensed,
                    BatchNumber: batch?.BatchNumber,
                    ExpiryDate: batch?.ExpiryDate,
                    InstructionsArabic: instAr,
                    InstructionsEnglish: instEn,
                    WarningsArabic: warnAr,
                    WarningsEnglish: warnEn,
                    DispensedDate: dispensedDate,
                    PharmacistName: pharmacistName,
                    PrintableHtmlLabel: html
                );
            }).ToList();

            return Result.Success<IReadOnlyList<PharmacyDispensingLabelDto>>(labels);
        }

        #endregion

        #region Private Helpers

        private static MedicationCatalogItemResponse MapCatalogItemToResponse(MedicationCatalogItem m, int totalStock)
        {
            return new MedicationCatalogItemResponse(
                Id: m.Id,
                TradeName: m.TradeName,
                GenericName: m.GenericName,
                AtcCode: m.AtcCode,
                DosageForm: m.DosageForm,
                Strength: m.Strength,
                Route: m.Route,
                ScheduleClass: m.ScheduleClass,
                UnitPriceEGP: m.UnitPriceEGP,
                ReorderThreshold: m.ReorderThreshold,
                TotalStockAvailable: totalStock,
                IsLowStock: totalStock <= m.ReorderThreshold,
                IsActive: m.IsActive
            );
        }

        #endregion
    }
}

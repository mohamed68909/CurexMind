using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Emergency;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class EmergencyDepartmentService : IEmergencyDepartmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EmergencyDepartmentService> _logger;

        public EmergencyDepartmentService(
            ApplicationDbContext context,
            ILogger<EmergencyDepartmentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Rapid Registration & Accessioning

        public async Task<Result<EmergencyVisitResponse>> RegisterVisitAsync(RegisterEmergencyVisitRequest request, CancellationToken cancellationToken = default)
        {
            string patientName = "Unidentified Trauma Patient";
            string mrn = "UNIDENTIFIED";

            if (request.PatientId.HasValue)
            {
                var patient = await _context.Patients
                    .Include(p => p.User)
                    .FirstOrDefaultAsync(p => p.PatientId == request.PatientId.Value, cancellationToken);

                if (patient != null)
                {
                    patientName = patient.User?.FullName ?? "Unknown Patient";
                    mrn = patient.MedicalRecordNumber;
                }
            }

            var monthPrefix = $"EMG-{DateTime.UtcNow:yyyyMM}-";
            var countThisMonth = await _context.EmergencyVisits
                .IgnoreQueryFilters()
                .CountAsync(v => v.EmergencyAccessionNumber.StartsWith(monthPrefix), cancellationToken);

            var accessionNumber = $"{monthPrefix}{(countThisMonth + 1):D5}";
            var traumaAlias = request.IsUnidentifiedPatient
                ? (request.TraumaAlias ?? $"TRAUMA-UNKNOWN-{DateTime.UtcNow:HHmmss}")
                : null;

            var visit = new EmergencyVisit
            {
                Id = Guid.CreateVersion7(),
                EmergencyAccessionNumber = accessionNumber,
                PatientId = request.PatientId,
                IsUnidentifiedPatient = request.IsUnidentifiedPatient,
                TraumaAlias = traumaAlias,
                ArrivalTime = DateTime.UtcNow,
                ChiefComplaint = request.ChiefComplaint.Trim(),
                ArrivalMode = request.ArrivalMode.Trim(),
                AssignedBayName = request.AssignedBayName?.Trim() ?? "Triage Bay",
                BayType = request.BayType,
                Status = EmergencyVisitStatus.Arrived
            };

            await _context.EmergencyVisits.AddAsync(visit, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapVisitToResponse(visit, patientName, mrn, null, null));
        }

        public async Task<Result<EmergencyVisitResponse>> GetVisitByIdAsync(Guid visitId, CancellationToken cancellationToken = default)
        {
            var visit = await _context.EmergencyVisits
                .Include(v => v.Patient).ThenInclude(p => p!.User)
                .Include(v => v.AssignedDoctor).ThenInclude(d => d!.User)
                .Include(v => v.AssignedNurseUser)
                .FirstOrDefaultAsync(v => v.Id == visitId, cancellationToken);

            if (visit == null)
            {
                return Result.Failure<EmergencyVisitResponse>(EmergencyErrors.VisitNotFound);
            }

            var patientName = visit.IsUnidentifiedPatient
                ? (visit.TraumaAlias ?? "Unidentified Trauma Patient")
                : (visit.Patient?.User?.FullName ?? "Unknown Patient");

            var mrn = visit.IsUnidentifiedPatient ? "UNIDENTIFIED" : (visit.Patient?.MedicalRecordNumber ?? string.Empty);

            return Result.Success(MapVisitToResponse(
                visit,
                patientName,
                mrn,
                visit.AssignedDoctor?.FullName ?? visit.AssignedDoctor?.User?.FullName,
                visit.AssignedNurseUser?.FullName
            ));
        }

        #endregion

        #region ESI 1–5 Clinical Triage Scoring & Red-Flag Alerts

        public async Task<Result<EmergencyTriageAssessmentResponse>> RecordTriageAssessmentAsync(Guid visitId, string nurseUserId, RecordTriageAssessmentRequest request, CancellationToken cancellationToken = default)
        {
            var visit = await _context.EmergencyVisits.FindAsync([visitId], cancellationToken);
            if (visit == null)
            {
                return Result.Failure<EmergencyTriageAssessmentResponse>(EmergencyErrors.VisitNotFound);
            }

            if (visit.Status == EmergencyVisitStatus.Discharged || visit.Status == EmergencyVisitStatus.LeftAgainstMedicalAdvice || visit.Status == EmergencyVisitStatus.Deceased)
            {
                return Result.Failure<EmergencyTriageAssessmentResponse>(EmergencyErrors.VisitAlreadyDisposed);
            }

            var nurse = await _context.Users.FindAsync([nurseUserId], cancellationToken);

            // Physiological Red Flags Check (Adult & Pediatric Shock, Hypoxia, Severe Altered Mental Status)
            bool hasRedFlags = (request.OxygenSaturationSpo2.HasValue && request.OxygenSaturationSpo2.Value < 90.0)
                || (request.HeartRateBpm.HasValue && (request.HeartRateBpm.Value > 130 || request.HeartRateBpm.Value < 45))
                || (request.BloodPressureSystolic.HasValue && request.BloodPressureSystolic.Value < 90)
                || (request.GlasgowComaScaleGcs.HasValue && request.GlasgowComaScaleGcs.Value <= 8);

            var assessment = new EmergencyTriageAssessment
            {
                Id = Guid.NewGuid(),
                EmergencyVisitId = visitId,
                TriageNurseUserId = nurseUserId,
                AssessedAt = DateTime.UtcNow,
                EsiLevel = request.EsiLevel,
                TemperatureCelsius = request.TemperatureCelsius,
                HeartRateBpm = request.HeartRateBpm,
                BloodPressureSystolic = request.BloodPressureSystolic,
                BloodPressureDiastolic = request.BloodPressureDiastolic,
                RespiratoryRate = request.RespiratoryRate,
                OxygenSaturationSpo2 = request.OxygenSaturationSpo2,
                GlasgowComaScaleGcs = request.GlasgowComaScaleGcs,
                PainScore0to10 = request.PainScore0to10,
                HasHighRiskRedFlags = hasRedFlags,
                TriageNotes = request.TriageNotes?.Trim()
            };

            await _context.EmergencyTriageAssessments.AddAsync(assessment, cancellationToken);

            visit.CurrentEsiLevel = request.EsiLevel;
            visit.Status = EmergencyVisitStatus.Triaged;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new EmergencyTriageAssessmentResponse(
                Id: assessment.Id,
                EmergencyVisitId: assessment.EmergencyVisitId,
                TriageNurseName: nurse?.FullName,
                AssessedAt: assessment.AssessedAt,
                EsiLevel: assessment.EsiLevel,
                TemperatureCelsius: assessment.TemperatureCelsius,
                HeartRateBpm: assessment.HeartRateBpm,
                BloodPressureSystolic: assessment.BloodPressureSystolic,
                BloodPressureDiastolic: assessment.BloodPressureDiastolic,
                RespiratoryRate: assessment.RespiratoryRate,
                OxygenSaturationSpo2: assessment.OxygenSaturationSpo2,
                GlasgowComaScaleGcs: assessment.GlasgowComaScaleGcs,
                PainScore0to10: assessment.PainScore0to10,
                HasHighRiskRedFlags: assessment.HasHighRiskRedFlags,
                TriageNotes: assessment.TriageNotes
            ));
        }

        #endregion

        #region Real-Time ED Tracking Board

        public async Task<Result<IReadOnlyList<EmergencyVisitResponse>>> GetTrackingBoardAsync(EmergencyTrackingBoardFilterRequest filter, CancellationToken cancellationToken = default)
        {
            var query = _context.EmergencyVisits
                .Include(v => v.Patient).ThenInclude(p => p!.User)
                .Include(v => v.AssignedDoctor).ThenInclude(d => d!.User)
                .Include(v => v.AssignedNurseUser)
                .AsQueryable();

            if (filter.BayType.HasValue)
            {
                query = query.Where(v => v.BayType == filter.BayType.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(v => v.Status == filter.Status.Value);
            }
            else
            {
                // Default: Active ED visits
                query = query.Where(v => v.Status != EmergencyVisitStatus.Discharged
                                      && v.Status != EmergencyVisitStatus.LeftAgainstMedicalAdvice
                                      && v.Status != EmergencyVisitStatus.Deceased);
            }

            if (filter.EsiLevel.HasValue)
            {
                query = query.Where(v => v.CurrentEsiLevel == filter.EsiLevel.Value);
            }

            var visits = await query
                .OrderBy(v => v.CurrentEsiLevel ?? EsiTriageLevel.Level5_NonUrgent) // High acuity first
                .ThenBy(v => v.ArrivalTime)
                .ToListAsync(cancellationToken);

            var list = visits.Select(v =>
            {
                var patientName = v.IsUnidentifiedPatient
                    ? (v.TraumaAlias ?? "Unidentified Trauma Patient")
                    : (v.Patient?.User?.FullName ?? "Unknown Patient");

                var mrn = v.IsUnidentifiedPatient ? "UNIDENTIFIED" : (v.Patient?.MedicalRecordNumber ?? string.Empty);

                return MapVisitToResponse(
                    v,
                    patientName,
                    mrn,
                    v.AssignedDoctor?.FullName ?? v.AssignedDoctor?.User?.FullName,
                    v.AssignedNurseUser?.FullName
                );
            }).ToList();

            return Result.Success<IReadOnlyList<EmergencyVisitResponse>>(list);
        }

        #endregion

        #region Rapid Stat Orders & Nurse Execution

        public async Task<Result<EmergencyStatOrderResponse>> CreateStatOrderAsync(Guid visitId, Guid? doctorId, CreateStatOrderRequest request, CancellationToken cancellationToken = default)
        {
            var visit = await _context.EmergencyVisits.FindAsync([visitId], cancellationToken);
            if (visit == null)
            {
                return Result.Failure<EmergencyStatOrderResponse>(EmergencyErrors.VisitNotFound);
            }

            Doctor? doctor = null;
            if (doctorId.HasValue)
            {
                doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == doctorId.Value, cancellationToken);
            }

            var order = new EmergencyStatOrder
            {
                Id = Guid.NewGuid(),
                EmergencyVisitId = visitId,
                DoctorId = doctorId,
                OrderType = request.OrderType,
                Description = request.Description.Trim(),
                OrderedAt = DateTime.UtcNow,
                IsStat = request.IsStat,
                IsExecuted = false
            };

            await _context.EmergencyStatOrders.AddAsync(order, cancellationToken);

            if (visit.Status == EmergencyVisitStatus.Arrived || visit.Status == EmergencyVisitStatus.Triaged)
            {
                visit.Status = EmergencyVisitStatus.InTreatment;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new EmergencyStatOrderResponse(
                Id: order.Id,
                EmergencyVisitId: order.EmergencyVisitId,
                DoctorName: doctor?.FullName ?? doctor?.User?.FullName ?? "Emergency Physician",
                OrderType: order.OrderType,
                Description: order.Description,
                OrderedAt: order.OrderedAt,
                IsStat: order.IsStat,
                IsExecuted: order.IsExecuted,
                ExecutedByNurseName: null,
                ExecutedAt: null,
                ExecutionNotes: null
            ));
        }

        public async Task<Result<EmergencyStatOrderResponse>> ExecuteStatOrderAsync(Guid orderId, string nurseUserId, ExecuteStatOrderRequest request, CancellationToken cancellationToken = default)
        {
            var order = await _context.EmergencyStatOrders
                .Include(o => o.Doctor).ThenInclude(d => d!.User)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

            if (order == null)
            {
                return Result.Failure<EmergencyStatOrderResponse>(EmergencyErrors.StatOrderNotFound);
            }

            if (order.IsExecuted)
            {
                return Result.Failure<EmergencyStatOrderResponse>(EmergencyErrors.StatOrderAlreadyExecuted);
            }

            var nurse = await _context.Users.FindAsync([nurseUserId], cancellationToken);

            order.IsExecuted = true;
            order.ExecutedByNurseUserId = nurseUserId;
            order.ExecutedAt = DateTime.UtcNow;
            order.ExecutionNotes = request.ExecutionNotes?.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new EmergencyStatOrderResponse(
                Id: order.Id,
                EmergencyVisitId: order.EmergencyVisitId,
                DoctorName: order.Doctor?.FullName ?? order.Doctor?.User?.FullName,
                OrderType: order.OrderType,
                Description: order.Description,
                OrderedAt: order.OrderedAt,
                IsStat: order.IsStat,
                IsExecuted: order.IsExecuted,
                ExecutedByNurseName: nurse?.FullName,
                ExecutedAt: order.ExecutedAt,
                ExecutionNotes: order.ExecutionNotes
            ));
        }

        #endregion

        #region Emergency Code Team Activation & Flow Sheet

        public async Task<Result<EmergencyCodeActivationResponse>> ActivateCodeTeamAsync(Guid visitId, string activatedByUserId, ActivateEmergencyCodeRequest request, CancellationToken cancellationToken = default)
        {
            var visit = await _context.EmergencyVisits.FindAsync([visitId], cancellationToken);
            if (visit == null)
            {
                return Result.Failure<EmergencyCodeActivationResponse>(EmergencyErrors.VisitNotFound);
            }

            var activatingUser = await _context.Users.FindAsync([activatedByUserId], cancellationToken);
            Doctor? leaderDoc = null;
            if (request.ResuscitationLeaderDoctorId.HasValue)
            {
                leaderDoc = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.ResuscitationLeaderDoctorId.Value, cancellationToken);
            }

            var code = new EmergencyCodeActivation
            {
                Id = Guid.NewGuid(),
                EmergencyVisitId = visitId,
                CodeType = request.CodeType,
                ActivatedAt = DateTime.UtcNow,
                ActivatedByUserId = activatedByUserId,
                ResuscitationLeaderDoctorId = request.ResuscitationLeaderDoctorId,
                CprCyclesCount = request.CprCyclesCount,
                DefibrillationShocksCount = request.DefibrillationShocksCount,
                EpinephrineDosesCount = request.EpinephrineDosesCount,
                AchievedRosc = request.AchievedRosc,
                RoscTime = request.RoscTime,
                OutcomeNotes = request.OutcomeNotes?.Trim()
            };

            await _context.EmergencyCodeActivations.AddAsync(code, cancellationToken);

            // Escalate to Resuscitation Acuity
            visit.CurrentEsiLevel = EsiTriageLevel.Level1_Resuscitation;
            visit.BayType = EmergencyBayType.Resuscitation;
            visit.AssignedBayName = "Resuscitation Suite 1";

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new EmergencyCodeActivationResponse(
                Id: code.Id,
                EmergencyVisitId: code.EmergencyVisitId,
                CodeType: code.CodeType,
                ActivatedAt: code.ActivatedAt,
                ActivatedByName: activatingUser?.FullName,
                ResuscitationLeaderDoctorName: leaderDoc?.FullName ?? leaderDoc?.User?.FullName,
                CprCyclesCount: code.CprCyclesCount,
                DefibrillationShocksCount: code.DefibrillationShocksCount,
                EpinephrineDosesCount: code.EpinephrineDosesCount,
                AchievedRosc: code.AchievedRosc,
                RoscTime: code.RoscTime,
                OutcomeNotes: code.OutcomeNotes
            ));
        }

        #endregion

        #region Disposition Management & Transitions of Care

        public async Task<Result<EmergencyVisitResponse>> ExecuteDispositionAsync(Guid visitId, ExecuteDispositionRequest request, CancellationToken cancellationToken = default)
        {
            var visit = await _context.EmergencyVisits
                .Include(v => v.Patient).ThenInclude(p => p!.User)
                .Include(v => v.AssignedDoctor).ThenInclude(d => d!.User)
                .Include(v => v.AssignedNurseUser)
                .FirstOrDefaultAsync(v => v.Id == visitId, cancellationToken);

            if (visit == null)
            {
                return Result.Failure<EmergencyVisitResponse>(EmergencyErrors.VisitNotFound);
            }

            if (visit.Status == EmergencyVisitStatus.Discharged || visit.Status == EmergencyVisitStatus.LeftAgainstMedicalAdvice || visit.Status == EmergencyVisitStatus.Deceased)
            {
                return Result.Failure<EmergencyVisitResponse>(EmergencyErrors.VisitAlreadyDisposed);
            }

            visit.DispositionType = request.DispositionType;
            visit.DispositionTime = DateTime.UtcNow;
            visit.DispositionNotes = request.DispositionNotes?.Trim();

            // Set final status based on disposition
            visit.Status = request.DispositionType switch
            {
                EmergencyDispositionType.DischargeHome => EmergencyVisitStatus.Discharged,
                EmergencyDispositionType.AdmitToInpatientWard or EmergencyDispositionType.AdmitToICU => EmergencyVisitStatus.Admitted,
                EmergencyDispositionType.TransferToEmergencyOR => EmergencyVisitStatus.TransferredToOR,
                EmergencyDispositionType.LeftAgainstMedicalAdvice => EmergencyVisitStatus.LeftAgainstMedicalAdvice,
                EmergencyDispositionType.DeceasedInED => EmergencyVisitStatus.Deceased,
                _ => EmergencyVisitStatus.Discharged
            };

            await _context.SaveChangesAsync(cancellationToken);

            var patientName = visit.IsUnidentifiedPatient
                ? (visit.TraumaAlias ?? "Unidentified Trauma Patient")
                : (visit.Patient?.User?.FullName ?? "Unknown Patient");

            var mrn = visit.IsUnidentifiedPatient ? "UNIDENTIFIED" : (visit.Patient?.MedicalRecordNumber ?? string.Empty);

            return Result.Success(MapVisitToResponse(
                visit,
                patientName,
                mrn,
                visit.AssignedDoctor?.FullName ?? visit.AssignedDoctor?.User?.FullName,
                visit.AssignedNurseUser?.FullName
            ));
        }

        #endregion

        #region Formatted Printable Emergency Summary Report

        public async Task<Result<EmergencyPrintableSummaryResponse>> GeneratePrintableSummaryAsync(Guid visitId, CancellationToken cancellationToken = default)
        {
            var visit = await _context.EmergencyVisits
                .Include(v => v.Patient).ThenInclude(p => p!.User)
                .Include(v => v.AssignedDoctor).ThenInclude(d => d!.User)
                .Include(v => v.TriageAssessments).ThenInclude(t => t.TriageNurseUser)
                .Include(v => v.StatOrders).ThenInclude(s => s.Doctor).ThenInclude(d => d!.User)
                .Include(v => v.StatOrders).ThenInclude(s => s.ExecutedByNurseUser)
                .Include(v => v.CodeActivations).ThenInclude(c => c.ResuscitationLeaderDoctor).ThenInclude(d => d!.User)
                .FirstOrDefaultAsync(v => v.Id == visitId, cancellationToken);

            if (visit == null)
            {
                return Result.Failure<EmergencyPrintableSummaryResponse>(EmergencyErrors.VisitNotFound);
            }

            var patient = visit.Patient;
            var patientName = visit.IsUnidentifiedPatient
                ? (visit.TraumaAlias ?? "Unidentified Trauma Patient")
                : (patient?.User?.FullName ?? "Unknown Patient");

            var mrn = visit.IsUnidentifiedPatient ? "UNIDENTIFIED" : (patient?.MedicalRecordNumber ?? "-");
            int age = patient?.DateOfBirth != default ? DateTime.UtcNow.Year - patient.DateOfBirth.Year : 0;
            var doctorName = visit.AssignedDoctor?.FullName ?? visit.AssignedDoctor?.User?.FullName ?? "Emergency Attending Physician";

            var triageList = visit.TriageAssessments.Select(t => new EmergencyTriageAssessmentResponse(
                Id: t.Id,
                EmergencyVisitId: t.EmergencyVisitId,
                TriageNurseName: t.TriageNurseUser?.FullName,
                AssessedAt: t.AssessedAt,
                EsiLevel: t.EsiLevel,
                TemperatureCelsius: t.TemperatureCelsius,
                HeartRateBpm: t.HeartRateBpm,
                BloodPressureSystolic: t.BloodPressureSystolic,
                BloodPressureDiastolic: t.BloodPressureDiastolic,
                RespiratoryRate: t.RespiratoryRate,
                OxygenSaturationSpo2: t.OxygenSaturationSpo2,
                GlasgowComaScaleGcs: t.GlasgowComaScaleGcs,
                PainScore0to10: t.PainScore0to10,
                HasHighRiskRedFlags: t.HasHighRiskRedFlags,
                TriageNotes: t.TriageNotes
            )).OrderBy(t => t.AssessedAt).ToList();

            var statOrdersList = visit.StatOrders.Select(o => new EmergencyStatOrderResponse(
                Id: o.Id,
                EmergencyVisitId: o.EmergencyVisitId,
                DoctorName: o.Doctor?.FullName ?? o.Doctor?.User?.FullName,
                OrderType: o.OrderType,
                Description: o.Description,
                OrderedAt: o.OrderedAt,
                IsStat: o.IsStat,
                IsExecuted: o.IsExecuted,
                ExecutedByNurseName: o.ExecutedByNurseUser?.FullName,
                ExecutedAt: o.ExecutedAt,
                ExecutionNotes: o.ExecutionNotes
            )).OrderBy(o => o.OrderedAt).ToList();

            var codeList = visit.CodeActivations.Select(c => new EmergencyCodeActivationResponse(
                Id: c.Id,
                EmergencyVisitId: c.EmergencyVisitId,
                CodeType: c.CodeType,
                ActivatedAt: c.ActivatedAt,
                ActivatedByName: null,
                ResuscitationLeaderDoctorName: c.ResuscitationLeaderDoctor?.FullName ?? c.ResuscitationLeaderDoctor?.User?.FullName,
                CprCyclesCount: c.CprCyclesCount,
                DefibrillationShocksCount: c.DefibrillationShocksCount,
                EpinephrineDosesCount: c.EpinephrineDosesCount,
                AchievedRosc: c.AchievedRosc,
                RoscTime: c.RoscTime,
                OutcomeNotes: c.OutcomeNotes
            )).OrderBy(c => c.ActivatedAt).ToList();

            var triageRows = string.Join("", triageList.Select(t =>
                $"<tr><td>{t.AssessedAt:HH:mm}</td><td><strong>{t.EsiLevel}</strong></td><td>{t.TemperatureCelsius?.ToString("F1") ?? "-"} °C</td><td>{t.BloodPressureSystolic}/{t.BloodPressureDiastolic}</td><td>{t.HeartRateBpm} bpm</td><td>{t.OxygenSaturationSpo2}%</td><td>GCS: {t.GlasgowComaScaleGcs} | Pain: {t.PainScore0to10}/10</td><td>{t.TriageNurseName ?? "-"}</td></tr>"
            ));

            var orderRows = string.Join("", statOrdersList.Select(o =>
                $"<tr><td>{o.OrderedAt:HH:mm}</td><td>{o.OrderType}</td><td><strong>{o.Description}</strong></td><td>{(o.IsExecuted ? $"✅ Executed at {o.ExecutedAt:HH:mm} by {o.ExecutedByNurseName}" : "⏳ Pending")}</td></tr>"
            ));

            var codeSection = codeList.Any()
                ? "<h3>Resuscitation & Code Team Log</h3>" + string.Join("", codeList.Select(c =>
                    $"<div style='background-color:#ffebee; border:1px solid red; padding:10px; margin:10px 0;'><strong>⚠️ {c.CodeType}</strong> | Leader: {c.ResuscitationLeaderDoctorName ?? "-"}<br/>CPR Cycles: {c.CprCyclesCount} | Defibrillation Shocks: {c.DefibrillationShocksCount} | Epinephrine Doses: {c.EpinephrineDosesCount}<br/>ROSC Achieved: {(c.AchievedRosc ? $"YES (at {c.RoscTime:HH:mm} UTC)" : "NO")}<br/>Notes: {c.OutcomeNotes}</div>"
                ))
                : "";

            var html = $@"
<!DOCTYPE html>
<html>
<head>
<title>Emergency Clinical Summary - {visit.EmergencyAccessionNumber}</title>
<style>
body {{ font-family: Arial, sans-serif; margin: 30px; color: #333; line-height: 1.4; }}
.header {{ text-align: center; border-bottom: 2px solid #b71c1c; padding-bottom: 10px; }}
.info-grid {{ display: grid; grid-template-columns: 1fr 1fr; margin: 15px 0; }}
table {{ width: 100%; border-collapse: collapse; margin: 15px 0; }}
th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; font-size: 12px; }}
th {{ background-color: #f5f5f5; }}
.disposition {{ background-color: #e8f5e9; border: 2px solid #2e7d32; padding: 15px; margin: 20px 0; }}
.footer {{ margin-top: 30px; border-top: 1px solid #ddd; padding-top: 10px; }}
</style>
</head>
<body>
<div class='header'>
  <h2>CurexMind Emergency Department & Trauma Center</h2>
  <h3>Emergency Clinical Visit & Triage Summary</h3>
  <p><strong>Accession No:</strong> {visit.EmergencyAccessionNumber} | <strong>Arrival:</strong> {visit.ArrivalTime:yyyy-MM-dd HH:mm} UTC | <strong>Mode:</strong> {visit.ArrivalMode}</p>
</div>
<div class='info-grid'>
  <div>
    <p><strong>Patient Name:</strong> {patientName}</p>
    <p><strong>MRN:</strong> {mrn}</p>
    <p><strong>Age / Gender:</strong> {age} Yrs / {patient?.Gender.ToString() ?? "Unknown"}</p>
  </div>
  <div>
    <p><strong>Chief Complaint:</strong> {visit.ChiefComplaint}</p>
    <p><strong>Assigned Bay:</strong> {visit.AssignedBayName} ({visit.BayType})</p>
    <p><strong>Current ESI Level:</strong> {visit.CurrentEsiLevel?.ToString() ?? "Not Triaged"}</p>
  </div>
</div>
<h3>Triage & Vitals Progression</h3>
<table>
  <thead>
    <tr><th>Time</th><th>ESI</th><th>Temp</th><th>BP</th><th>HR</th><th>SpO2</th><th>Neuro/Pain</th><th>Nurse</th></tr>
  </thead>
  <tbody>
    {triageRows}
  </tbody>
</table>
<h3>Stat Physician Orders & Executions</h3>
<table>
  <thead>
    <tr><th>Ordered</th><th>Type</th><th>Order Description</th><th>Status</th></tr>
  </thead>
  <tbody>
    {orderRows}
  </tbody>
</table>
{codeSection}
<div class='disposition'>
  <h4>Final Emergency Disposition: {visit.DispositionType?.ToString() ?? "Under Active Treatment"}</h4>
  <p><strong>Disposition Time:</strong> {visit.DispositionTime:yyyy-MM-dd HH:mm} UTC</p>
  <p><strong>Disposition Instructions / Notes:</strong> {visit.DispositionNotes ?? "-"}</p>
</div>
<div class='footer'>
  <p><strong>Attending Emergency Physician:</strong> {doctorName} (Electronically signed)</p>
</div>
</body>
</html>";

            return Result.Success(new EmergencyPrintableSummaryResponse(
                VisitId: visit.Id,
                EmergencyAccessionNumber: visit.EmergencyAccessionNumber,
                PatientName: patientName,
                MedicalRecordNumber: mrn,
                Gender: patient?.Gender.ToString() ?? "Unknown",
                Age: age,
                ChiefComplaint: visit.ChiefComplaint,
                ArrivalMode: visit.ArrivalMode,
                ArrivalTime: visit.ArrivalTime,
                AssignedBayName: visit.AssignedBayName,
                AttendingDoctorName: doctorName,
                EsiLevel: visit.CurrentEsiLevel,
                TriageAssessments: triageList,
                StatOrders: statOrdersList,
                CodeActivations: codeList,
                DispositionType: visit.DispositionType,
                DispositionTime: visit.DispositionTime,
                DispositionNotes: visit.DispositionNotes,
                PrintableHtmlSummary: html
            ));
        }

        #endregion

        #region Private Helpers

        private static EmergencyVisitResponse MapVisitToResponse(EmergencyVisit v, string patientName, string mrn, string? docName, string? nurseName)
        {
            var elapsed = (int)(DateTime.UtcNow - v.ArrivalTime).TotalMinutes;
            return new EmergencyVisitResponse(
                Id: v.Id,
                EmergencyAccessionNumber: v.EmergencyAccessionNumber,
                BarcodeString: v.BarcodeString,
                PatientId: v.PatientId,
                PatientName: patientName,
                MedicalRecordNumber: mrn,
                IsUnidentifiedPatient: v.IsUnidentifiedPatient,
                TraumaAlias: v.TraumaAlias,
                ArrivalTime: v.ArrivalTime,
                ChiefComplaint: v.ChiefComplaint,
                ArrivalMode: v.ArrivalMode,
                AssignedDoctorId: v.AssignedDoctorId,
                AssignedDoctorName: docName,
                AssignedNurseName: nurseName,
                AssignedBayName: v.AssignedBayName,
                BayType: v.BayType,
                Status: v.Status,
                CurrentEsiLevel: v.CurrentEsiLevel,
                DispositionType: v.DispositionType,
                DispositionTime: v.DispositionTime,
                DispositionNotes: v.DispositionNotes,
                ElapsedMinutesInED: elapsed
            );
        }

        #endregion
    }
}

using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.EMR;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class EmrCdssService : IEmrCdssService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EmrCdssService> _logger;

        public EmrCdssService(
            ApplicationDbContext context,
            ILogger<EmrCdssService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Longitudinal Timeline Aggregator

        public async Task<Result<LongitudinalPatientTimelineResponse>> GetLongitudinalTimelineAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == patientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<LongitudinalPatientTimelineResponse>(PatientErrors.NotFound);
            }

            var events = new List<TimelineEventItemResponse>();

            // 1. Clinical Encounters
            var encounters = await _context.ClinicalEncounters
                .Include(e => e.Doctor).ThenInclude(d => d!.User)
                .Where(e => e.PatientId == patientId)
                .ToListAsync(cancellationToken);

            foreach (var enc in encounters)
            {
                events.Add(new TimelineEventItemResponse(
                    EventId: enc.Id,
                    EventType: TimelineEventType.ClinicalEncounter,
                    EventDate: enc.EncounterDate,
                    Title: $"Clinical Encounter - {enc.PrimaryDiagnosisName ?? "General Consultation"}",
                    Summary: $"Chief Complaint: {enc.ChiefComplaint}",
                    PerformedByName: enc.Doctor?.FullName ?? enc.Doctor?.User?.FullName,
                    ClinicalDetails: enc.DiagnosisNotes ?? enc.PrimaryDiagnosisCode
                ));
            }

            // 2. Vital Signs
            var vitals = await _context.VitalSignsRecords
                .Where(v => v.PatientId == patientId)
                .ToListAsync(cancellationToken);

            foreach (var vit in vitals)
            {
                events.Add(new TimelineEventItemResponse(
                    EventId: vit.Id,
                    EventType: TimelineEventType.VitalSignsRecorded,
                    EventDate: vit.RecordedAt,
                    Title: "Vital Signs Recorded",
                    Summary: $"BP: {vit.SystolicBP}/{vit.DiastolicBP} mmHg, HR: {vit.HeartRate} bpm, Temp: {vit.TemperatureCelsius:F1} °C, SpO2: {vit.OxygenSaturation}%",
                    PerformedByName: null,
                    ClinicalDetails: $"BMI: {vit.Bmi:F1}, RespRate: {vit.RespiratoryRate} rpm"
                ));
            }

            // 3. Lab Specimens & Results
            var labSpecimens = await _context.LabSpecimens
                .Include(l => l.VerificationReport)
                .Where(l => l.PatientId == patientId)
                .ToListAsync(cancellationToken);

            foreach (var lab in labSpecimens)
            {
                events.Add(new TimelineEventItemResponse(
                    EventId: lab.Id,
                    EventType: TimelineEventType.LabResultVerified,
                    EventDate: lab.VerificationReport?.VerifiedAt ?? lab.ReceivedAt ?? lab.CollectedAt ?? DateTime.UtcNow,
                    Title: $"Laboratory Specimen - {lab.SpecimenType}",
                    Summary: $"Accession: {lab.AccessionNumber}, Status: {lab.Status}",
                    PerformedByName: lab.VerificationReport != null ? "Laboratory Pathologist" : "Lab Technician",
                    ClinicalDetails: lab.VerificationReport?.PathologistComments ?? "Routine Specimen Analysis"
                ));
            }

            // 4. Radiology Studies
            var radStudies = await _context.RadiologyStudies
                .Include(r => r.Report)
                .Where(r => r.PatientId == patientId)
                .ToListAsync(cancellationToken);

            foreach (var rad in radStudies)
            {
                events.Add(new TimelineEventItemResponse(
                    EventId: rad.Id,
                    EventType: TimelineEventType.RadiologyReportApproved,
                    EventDate: rad.ScheduledAt,
                    Title: $"Radiology Study - {rad.ModalityType} ({rad.StudyDescription})",
                    Summary: $"Accession: {rad.AccessionNumber}, Priority: {rad.Priority}",
                    PerformedByName: null,
                    ClinicalDetails: rad.Report?.Impression ?? rad.StudyDescription
                ));
            }

            // 5. Emergency Visits
            var emgVisits = await _context.EmergencyVisits
                .Where(e => e.PatientId == patientId)
                .ToListAsync(cancellationToken);

            foreach (var emg in emgVisits)
            {
                events.Add(new TimelineEventItemResponse(
                    EventId: emg.Id,
                    EventType: TimelineEventType.EmergencyVisitArrived,
                    EventDate: emg.ArrivalTime,
                    Title: $"Emergency Visit - {emg.EmergencyAccessionNumber}",
                    Summary: $"Acuity: {emg.CurrentEsiLevel?.ToString() ?? "Arrived"}, Bay: {emg.AssignedBayName}",
                    PerformedByName: null,
                    ClinicalDetails: emg.ChiefComplaint
                ));
            }

            // 6. Clinical Problems
            var problems = await _context.ClinicalProblems
                .Include(p => p.DiagnosingDoctor).ThenInclude(d => d!.User)
                .Where(p => p.PatientId == patientId)
                .ToListAsync(cancellationToken);

            foreach (var prob in problems)
            {
                events.Add(new TimelineEventItemResponse(
                    EventId: prob.Id,
                    EventType: TimelineEventType.ProblemDiagnosed,
                    EventDate: prob.DiagnosedDate,
                    Title: $"Diagnosed Condition - {prob.Description} ({prob.Icd10Code})",
                    Summary: $"Status: {prob.Status}",
                    PerformedByName: prob.DiagnosingDoctor?.FullName ?? prob.DiagnosingDoctor?.User?.FullName,
                    ClinicalDetails: prob.ClinicalNotes
                ));
            }

            var orderedEvents = events.OrderByDescending(e => e.EventDate).ToList();
            int age = patient.DateOfBirth != default ? DateTime.UtcNow.Year - patient.DateOfBirth.Year : 0;

            return Result.Success(new LongitudinalPatientTimelineResponse(
                PatientId: patient.PatientId,
                PatientName: patient.User?.FullName ?? "Unknown",
                MedicalRecordNumber: patient.MedicalRecordNumber,
                Gender: patient.Gender.ToString(),
                Age: age,
                TimelineEvents: orderedEvents
            ));
        }

        #endregion

        #region CDSS Rule Engine

        public async Task<Result<IReadOnlyList<PatientCdssAlertResponse>>> EvaluateCdssRulesAsync(Guid patientId, EvaluateCdssRulesRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.FindAsync([patientId], cancellationToken);
            if (patient == null)
            {
                return Result.Failure<IReadOnlyList<PatientCdssAlertResponse>>(PatientErrors.NotFound);
            }

            var generatedAlerts = new List<PatientCdssAlert>();

            // Rule 1: qSOFA Sepsis Early Warning
            // Score >= 2 based on: RR >= 22, Altered Mental (GCS < 15), SBP <= 100
            int qSofaScore = 0;
            if (request.RespiratoryRate.HasValue && request.RespiratoryRate.Value >= 22) qSofaScore++;
            if (request.GlasgowComaScaleGcs.HasValue && request.GlasgowComaScaleGcs.Value < 15) qSofaScore++;
            if (request.BloodPressureSystolic.HasValue && request.BloodPressureSystolic.Value <= 100) qSofaScore++;

            if (qSofaScore >= 2)
            {
                var alert = new PatientCdssAlert
                {
                    Id = Guid.CreateVersion7(),
                    PatientId = patientId,
                    RuleType = CdssRuleType.SepsisEarlyWarning_qSOFA,
                    Severity = CdssAlertSeverity.CriticalHighRisk,
                    AlertMessage = $"qSOFA Sepsis Score = {qSofaScore}/3 (High Risk of Sepsis / Severe In-Hospital Deterioration)",
                    ClinicalRecommendation = "Immediately obtain Blood Cultures x2, check Serum Lactate, administer 30ml/kg IV crystalloids, and initiate broad-spectrum IV antimicrobials within 1 hour.",
                    TriggeredAt = DateTime.UtcNow,
                    IsAcknowledged = false
                };
                generatedAlerts.Add(alert);
            }

            // Rule 2: Acute Kidney Injury (AKI) Creatinine Spike (>= 1.5x baseline)
            if (request.CurrentSerumCreatinineMgDl.HasValue && request.BaselineSerumCreatinineMgDl.HasValue && request.BaselineSerumCreatinineMgDl.Value > 0)
            {
                var ratio = request.CurrentSerumCreatinineMgDl.Value / request.BaselineSerumCreatinineMgDl.Value;
                if (ratio >= 1.5m)
                {
                    var alert = new PatientCdssAlert
                    {
                        Id = Guid.CreateVersion7(),
                        PatientId = patientId,
                        RuleType = CdssRuleType.AcuteKidneyInjury_AKI,
                        Severity = CdssAlertSeverity.SevereWarning,
                        AlertMessage = $"Serum Creatinine elevated {ratio:F2}x over baseline ({request.CurrentSerumCreatinineMgDl:F2} vs {request.BaselineSerumCreatinineMgDl:F2} mg/dL). KDIGO Stage 1+ AKI criteria met.",
                        ClinicalRecommendation = "Withhold nephrotoxic agents (NSAIDs, ACEi/ARBs, Aminoglycosides), assess fluid balance, and monitor urine output.",
                        TriggeredAt = DateTime.UtcNow,
                        IsAcknowledged = false
                    };
                    generatedAlerts.Add(alert);
                }
            }

            // Rule 3: Vital Signs Hypoxia Deterioration (SpO2 < 90%)
            if (request.OxygenSaturationSpo2.HasValue && request.OxygenSaturationSpo2.Value < 90.0)
            {
                var alert = new PatientCdssAlert
                {
                    Id = Guid.CreateVersion7(),
                    PatientId = patientId,
                    RuleType = CdssRuleType.VitalSignDeterioration_NEWS,
                    Severity = CdssAlertSeverity.SevereWarning,
                    AlertMessage = $"Severe Hypoxemia detected: SpO2 = {request.OxygenSaturationSpo2:F1}% on room air.",
                    ClinicalRecommendation = "Start supplemental oxygen immediately targeting SpO2 94-98% (or 88-92% if COPD), check ABG, and obtain urgent chest radiograph.",
                    TriggeredAt = DateTime.UtcNow,
                    IsAcknowledged = false
                };
                generatedAlerts.Add(alert);
            }

            if (generatedAlerts.Any())
            {
                await _context.PatientCdssAlerts.AddRangeAsync(generatedAlerts, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            var responses = generatedAlerts.Select(a => new PatientCdssAlertResponse(
                Id: a.Id,
                PatientId: a.PatientId,
                RuleType: a.RuleType,
                Severity: a.Severity,
                AlertMessage: a.AlertMessage,
                ClinicalRecommendation: a.ClinicalRecommendation,
                TriggeredAt: a.TriggeredAt,
                IsAcknowledged: a.IsAcknowledged,
                AcknowledgedByDoctorName: null,
                AcknowledgedAt: null,
                OverrideReason: null
            )).ToList();

            return Result.Success<IReadOnlyList<PatientCdssAlertResponse>>(responses);
        }

        public async Task<Result<PatientCdssAlertResponse>> AcknowledgeCdssAlertAsync(Guid alertId, AcknowledgeCdssAlertRequest request, CancellationToken cancellationToken = default)
        {
            var alert = await _context.PatientCdssAlerts
                .Include(a => a.AcknowledgedByDoctor).ThenInclude(d => d!.User)
                .FirstOrDefaultAsync(a => a.Id == alertId, cancellationToken);

            if (alert == null)
            {
                return Result.Failure<PatientCdssAlertResponse>(EmrErrors.AlertNotFound);
            }

            if (alert.IsAcknowledged)
            {
                return Result.Failure<PatientCdssAlertResponse>(EmrErrors.AlertAlreadyAcknowledged);
            }

            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);

            alert.IsAcknowledged = true;
            alert.AcknowledgedByDoctorId = request.DoctorId;
            alert.AcknowledgedAt = DateTime.UtcNow;
            alert.OverrideReason = request.OverrideReason.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new PatientCdssAlertResponse(
                Id: alert.Id,
                PatientId: alert.PatientId,
                RuleType: alert.RuleType,
                Severity: alert.Severity,
                AlertMessage: alert.AlertMessage,
                ClinicalRecommendation: alert.ClinicalRecommendation,
                TriggeredAt: alert.TriggeredAt,
                IsAcknowledged: alert.IsAcknowledged,
                AcknowledgedByDoctorName: doctor?.FullName ?? doctor?.User?.FullName,
                AcknowledgedAt: alert.AcknowledgedAt,
                OverrideReason: alert.OverrideReason
            ));
        }

        public async Task<Result<IReadOnlyList<PatientCdssAlertResponse>>> GetPendingAlertsForPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var alerts = await _context.PatientCdssAlerts
                .Include(a => a.AcknowledgedByDoctor).ThenInclude(d => d!.User)
                .Where(a => a.PatientId == patientId && !a.IsAcknowledged)
                .OrderByDescending(a => a.Severity)
                .ThenByDescending(a => a.TriggeredAt)
                .ToListAsync(cancellationToken);

            var responses = alerts.Select(a => new PatientCdssAlertResponse(
                Id: a.Id,
                PatientId: a.PatientId,
                RuleType: a.RuleType,
                Severity: a.Severity,
                AlertMessage: a.AlertMessage,
                ClinicalRecommendation: a.ClinicalRecommendation,
                TriggeredAt: a.TriggeredAt,
                IsAcknowledged: a.IsAcknowledged,
                AcknowledgedByDoctorName: a.AcknowledgedByDoctor?.FullName ?? a.AcknowledgedByDoctor?.User?.FullName,
                AcknowledgedAt: a.AcknowledgedAt,
                OverrideReason: a.OverrideReason
            )).ToList();

            return Result.Success<IReadOnlyList<PatientCdssAlertResponse>>(responses);
        }

        #endregion

        #region Clinical Problem List

        public async Task<Result<ClinicalProblemResponse>> AddProblemAsync(Guid patientId, CreateClinicalProblemRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.FindAsync([patientId], cancellationToken);
            if (patient == null)
            {
                return Result.Failure<ClinicalProblemResponse>(PatientErrors.NotFound);
            }

            Doctor? doc = null;
            if (request.DiagnosingDoctorId.HasValue)
            {
                doc = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.DiagnosingDoctorId.Value, cancellationToken);
            }

            var problem = new ClinicalProblem
            {
                Id = Guid.CreateVersion7(),
                PatientId = patientId,
                Icd10Code = request.Icd10Code.Trim().ToUpper(),
                Description = request.Description.Trim(),
                Status = request.Status,
                DiagnosedDate = request.DiagnosedDate,
                DiagnosingDoctorId = request.DiagnosingDoctorId,
                ClinicalNotes = request.ClinicalNotes?.Trim()
            };

            await _context.ClinicalProblems.AddAsync(problem, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new ClinicalProblemResponse(
                Id: problem.Id,
                PatientId: problem.PatientId,
                Icd10Code: problem.Icd10Code,
                Description: problem.Description,
                Status: problem.Status,
                DiagnosedDate: problem.DiagnosedDate,
                ResolvedDate: problem.ResolvedDate,
                DiagnosingDoctorName: doc?.FullName ?? doc?.User?.FullName,
                ClinicalNotes: problem.ClinicalNotes
            ));
        }

        public async Task<Result<IReadOnlyList<ClinicalProblemResponse>>> GetProblemsForPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var problems = await _context.ClinicalProblems
                .Include(p => p.DiagnosingDoctor).ThenInclude(d => d!.User)
                .Where(p => p.PatientId == patientId)
                .OrderBy(p => p.Status)
                .ThenByDescending(p => p.DiagnosedDate)
                .ToListAsync(cancellationToken);

            var responses = problems.Select(p => new ClinicalProblemResponse(
                Id: p.Id,
                PatientId: p.PatientId,
                Icd10Code: p.Icd10Code,
                Description: p.Description,
                Status: p.Status,
                DiagnosedDate: p.DiagnosedDate,
                ResolvedDate: p.ResolvedDate,
                DiagnosingDoctorName: p.DiagnosingDoctor?.FullName ?? p.DiagnosingDoctor?.User?.FullName,
                ClinicalNotes: p.ClinicalNotes
            )).ToList();

            return Result.Success<IReadOnlyList<ClinicalProblemResponse>>(responses);
        }

        public async Task<Result<ClinicalProblemResponse>> ResolveProblemAsync(Guid problemId, ResolveClinicalProblemRequest request, CancellationToken cancellationToken = default)
        {
            var problem = await _context.ClinicalProblems
                .Include(p => p.DiagnosingDoctor).ThenInclude(d => d!.User)
                .FirstOrDefaultAsync(p => p.Id == problemId, cancellationToken);

            if (problem == null)
            {
                return Result.Failure<ClinicalProblemResponse>(EmrErrors.ProblemNotFound);
            }

            problem.Status = ProblemStatus.Resolved;
            problem.ResolvedDate = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(request.ClinicalNotes))
            {
                problem.ClinicalNotes = (problem.ClinicalNotes != null ? problem.ClinicalNotes + " | " : "") + request.ClinicalNotes.Trim();
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new ClinicalProblemResponse(
                Id: problem.Id,
                PatientId: problem.PatientId,
                Icd10Code: problem.Icd10Code,
                Description: problem.Description,
                Status: problem.Status,
                DiagnosedDate: problem.DiagnosedDate,
                ResolvedDate: problem.ResolvedDate,
                DiagnosingDoctorName: problem.DiagnosingDoctor?.FullName ?? problem.DiagnosingDoctor?.User?.FullName,
                ClinicalNotes: problem.ClinicalNotes
            ));
        }

        #endregion

        #region Chronic Care Management Plans

        public async Task<Result<ChronicCarePlanResponse>> CreateCarePlanAsync(Guid patientId, CreateChronicCarePlanRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.FindAsync([patientId], cancellationToken);
            if (patient == null)
            {
                return Result.Failure<ChronicCarePlanResponse>(PatientErrors.NotFound);
            }

            Doctor? doc = null;
            if (request.PrimaryDoctorId.HasValue)
            {
                doc = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.PrimaryDoctorId.Value, cancellationToken);
            }

            var plan = new ChronicCarePlan
            {
                Id = Guid.CreateVersion7(),
                PatientId = patientId,
                Condition = request.Condition,
                PrimaryDoctorId = request.PrimaryDoctorId,
                TargetBiometricGoals = request.TargetBiometricGoals.Trim(),
                ReviewFrequencyMonths = request.ReviewFrequencyMonths,
                CreatedDate = DateTime.UtcNow,
                NextReviewDate = DateTime.UtcNow.AddMonths(request.ReviewFrequencyMonths),
                IsActive = true,
                ActionPlanNotes = request.ActionPlanNotes?.Trim()
            };

            await _context.ChronicCarePlans.AddAsync(plan, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new ChronicCarePlanResponse(
                Id: plan.Id,
                PatientId: plan.PatientId,
                Condition: plan.Condition,
                PrimaryDoctorName: doc?.FullName ?? doc?.User?.FullName,
                TargetBiometricGoals: plan.TargetBiometricGoals,
                ReviewFrequencyMonths: plan.ReviewFrequencyMonths,
                CreatedDate: plan.CreatedDate,
                NextReviewDate: plan.NextReviewDate,
                IsActive: plan.IsActive,
                ActionPlanNotes: plan.ActionPlanNotes
            ));
        }

        public async Task<Result<IReadOnlyList<ChronicCarePlanResponse>>> GetCarePlansForPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var plans = await _context.ChronicCarePlans
                .Include(p => p.PrimaryDoctor).ThenInclude(d => d!.User)
                .Where(p => p.PatientId == patientId)
                .OrderByDescending(p => p.IsActive)
                .ThenBy(p => p.NextReviewDate)
                .ToListAsync(cancellationToken);

            var responses = plans.Select(p => new ChronicCarePlanResponse(
                Id: p.Id,
                PatientId: p.PatientId,
                Condition: p.Condition,
                PrimaryDoctorName: p.PrimaryDoctor?.FullName ?? p.PrimaryDoctor?.User?.FullName,
                TargetBiometricGoals: p.TargetBiometricGoals,
                ReviewFrequencyMonths: p.ReviewFrequencyMonths,
                CreatedDate: p.CreatedDate,
                NextReviewDate: p.NextReviewDate,
                IsActive: p.IsActive,
                ActionPlanNotes: p.ActionPlanNotes
            )).ToList();

            return Result.Success<IReadOnlyList<ChronicCarePlanResponse>>(responses);
        }

        #endregion

        #region SBAR Clinical Handover Summary

        public async Task<Result<ClinicalHandoverSbarResponse>> CreateSbarHandoverAsync(Guid patientId, string reportingUserId, CreateSbarHandoverRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.FindAsync([patientId], cancellationToken);
            if (patient == null)
            {
                return Result.Failure<ClinicalHandoverSbarResponse>(PatientErrors.NotFound);
            }

            var reportingUser = await _context.Users.FindAsync([reportingUserId], cancellationToken);
            ApplicationUser? receivingUser = null;
            if (!string.IsNullOrEmpty(request.ReceivingStaffUserId))
            {
                receivingUser = await _context.Users.FindAsync([request.ReceivingStaffUserId], cancellationToken);
            }

            var handover = new ClinicalHandoverSbar
            {
                Id = Guid.CreateVersion7(),
                PatientId = patientId,
                ReportingStaffUserId = reportingUserId,
                ReceivingStaffUserId = request.ReceivingStaffUserId,
                HandoverTime = DateTime.UtcNow,
                Situation = request.Situation.Trim(),
                Background = request.Background.Trim(),
                Assessment = request.Assessment.Trim(),
                Recommendation = request.Recommendation.Trim()
            };

            await _context.ClinicalHandoverSbars.AddAsync(handover, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new ClinicalHandoverSbarResponse(
                Id: handover.Id,
                PatientId: handover.PatientId,
                ReportingStaffName: reportingUser?.FullName,
                ReceivingStaffName: receivingUser?.FullName,
                HandoverTime: handover.HandoverTime,
                Situation: handover.Situation,
                Background: handover.Background,
                Assessment: handover.Assessment,
                Recommendation: handover.Recommendation
            ));
        }

        public async Task<Result<IReadOnlyList<ClinicalHandoverSbarResponse>>> GetSbarHandoversForPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var handovers = await _context.ClinicalHandoverSbars
                .Include(h => h.ReportingStaffUser)
                .Include(h => h.ReceivingStaffUser)
                .Where(h => h.PatientId == patientId)
                .OrderByDescending(h => h.HandoverTime)
                .ToListAsync(cancellationToken);

            var responses = handovers.Select(h => new ClinicalHandoverSbarResponse(
                Id: h.Id,
                PatientId: h.PatientId,
                ReportingStaffName: h.ReportingStaffUser?.FullName,
                ReceivingStaffName: h.ReceivingStaffUser?.FullName,
                HandoverTime: h.HandoverTime,
                Situation: h.Situation,
                Background: h.Background,
                Assessment: h.Assessment,
                Recommendation: h.Recommendation
            )).ToList();

            return Result.Success<IReadOnlyList<ClinicalHandoverSbarResponse>>(responses);
        }

        #endregion

        #region Standardized Longitudinal Medical Record Export

        public async Task<Result<LongitudinalRecordPrintResponse>> GenerateLongitudinalRecordPrintAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == patientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<LongitudinalRecordPrintResponse>(PatientErrors.NotFound);
            }

            var problemsResult = await GetProblemsForPatientAsync(patientId, cancellationToken);
            var activeProblems = problemsResult.Value.Where(p => p.Status == ProblemStatus.Active || p.Status == ProblemStatus.Controlled).ToList();
            var resolvedProblems = problemsResult.Value.Where(p => p.Status == ProblemStatus.Resolved || p.Status == ProblemStatus.Inactive).ToList();

            var carePlansResult = await GetCarePlansForPatientAsync(patientId, cancellationToken);
            var timelineResult = await GetLongitudinalTimelineAsync(patientId, cancellationToken);

            int age = patient.DateOfBirth != default ? DateTime.UtcNow.Year - patient.DateOfBirth.Year : 0;
            var patientName = patient.User?.FullName ?? "Unknown Patient";
            var bloodGroup = patient.BloodType.ToString();

            var activeProblemRows = string.Join("", activeProblems.Select(p =>
                $"<tr><td><strong>{p.Icd10Code}</strong></td><td>{p.Description}</td><td>{p.Status}</td><td>{p.DiagnosedDate:yyyy-MM-dd}</td><td>{p.DiagnosingDoctorName ?? "-"}</td></tr>"
            ));

            var carePlanRows = string.Join("", carePlansResult.Value.Select(c =>
                $"<tr><td><strong>{c.Condition}</strong></td><td>{c.TargetBiometricGoals}</td><td>Every {c.ReviewFrequencyMonths} Mo (Next: {c.NextReviewDate:yyyy-MM-dd})</td><td>{c.PrimaryDoctorName ?? "-"}</td></tr>"
            ));

            var timelineRows = string.Join("", timelineResult.Value.TimelineEvents.Take(20).Select(t =>
                $"<tr><td>{t.EventDate:yyyy-MM-dd HH:mm}</td><td>{t.EventType}</td><td><strong>{t.Title}</strong><br/><small>{t.Summary}</small></td><td>{t.PerformedByName ?? "-"}</td></tr>"
            ));

            var html = $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'/>
<title>Cumulative Longitudinal Patient Health Record - {patient.MedicalRecordNumber}</title>
<style>
body {{ font-family: Arial, sans-serif; margin: 30px; color: #2c3e50; line-height: 1.4; }}
.header {{ text-align: center; border-bottom: 2px solid #2980b9; padding-bottom: 15px; }}
.info-grid {{ display: grid; grid-template-columns: 1fr 1fr; margin: 15px 0; }}
table {{ width: 100%; border-collapse: collapse; margin: 15px 0; }}
th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; font-size: 12px; }}
th {{ background-color: #f2f6f9; }}
.footer {{ margin-top: 30px; border-top: 1px solid #ddd; padding-top: 10px; font-size: 11px; text-align: center; }}
</style>
</head>
<body>
<div class='header'>
  <h2>CurexMind Specialized Medical Center</h2>
  <h3>Longitudinal Patient Health Dossier (LPHR)</h3>
  <p><strong>MRN:</strong> {patient.MedicalRecordNumber} | <strong>Generated:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC</p>
</div>
<div class='info-grid'>
  <div>
    <p><strong>Patient Name:</strong> {patientName}</p>
    <p><strong>Date of Birth / Age:</strong> {patient.DateOfBirth:yyyy-MM-dd} ({age} Yrs)</p>
    <p><strong>Gender / Blood Type:</strong> {patient.Gender} / {bloodGroup}</p>
  </div>
  <div>
    <p><strong>National ID:</strong> {patient.NationalId}</p>
    <p><strong>Phone:</strong> {patient.User?.PhoneNumber ?? "-"}</p>
    <p><strong>Address:</strong> {patient.Address ?? "-"}</p>
  </div>
</div>

<h4>Active Problem List & Diagnoses</h4>
<table>
  <thead>
    <tr><th>ICD-10</th><th>Diagnosis</th><th>Status</th><th>Onset Date</th><th>Attending Physician</th></tr>
  </thead>
  <tbody>
    {(activeProblems.Any() ? activeProblemRows : "<tr><td colspan='5'>No active conditions documented.</td></tr>")}
  </tbody>
</table>

<h4>Chronic Disease Management Care Plans</h4>
<table>
  <thead>
    <tr><th>Condition</th><th>Target Biometric Goals</th><th>Surveillance Frequency</th><th>Lead Doctor</th></tr>
  </thead>
  <tbody>
    {(carePlansResult.Value.Any() ? carePlanRows : "<tr><td colspan='4'>No active chronic care plans.</td></tr>")}
  </tbody>
</table>

<h4>Chronological Lifetime Clinical Events Timeline</h4>
<table>
  <thead>
    <tr><th>Date & Time</th><th>Event Category</th><th>Clinical Summary</th><th>Clinician / Department</th></tr>
  </thead>
  <tbody>
    {timelineRows}
  </tbody>
</table>

<div class='footer'>
  <p>Official Medical Record Export generated by CurexMind Integrated EMR & Clinical Decision Support System.</p>
</div>
</body>
</html>";

            return Result.Success(new LongitudinalRecordPrintResponse(
                PatientId: patient.PatientId,
                PatientName: patientName,
                MedicalRecordNumber: patient.MedicalRecordNumber,
                Gender: patient.Gender.ToString(),
                Age: age,
                BloodGroup: bloodGroup,
                ActiveProblems: activeProblems,
                ResolvedProblems: resolvedProblems,
                CarePlans: carePlansResult.Value,
                TimelineEvents: timelineResult.Value.TimelineEvents,
                PrintableHtmlDossier: html
            ));
        }

        #endregion

        #region Real-Time Drug-Drug Interaction & Allergy Screening

        public async Task<Result<RealTimeMedicationScreeningResponse>> ScreenCandidateMedicationsAsync(Guid patientId, ScreenCandidateMedicationsRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .Include(p => p.Allergies)
                .FirstOrDefaultAsync(p => p.PatientId == patientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<RealTimeMedicationScreeningResponse>(PatientErrors.NotFound);
            }

            var allMedications = new List<string>();
            var candidateLower = request.CandidateMedications
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m.Trim().ToLowerInvariant())
                .Distinct()
                .ToList();

            allMedications.AddRange(candidateLower);

            var activePrescriptionsCount = 0;
            if (request.IncludeActivePrescriptions)
            {
                var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
                var activePrescriptions = await _context.Prescriptions
                    .Include(p => p.Items)
                    .Where(p => p.PatientId == patientId && !p.IsCancelled && p.IssueDate >= thirtyDaysAgo)
                    .ToListAsync(cancellationToken);

                var activeMeds = activePrescriptions
                    .SelectMany(p => p.Items)
                    .Select(i => i.MedicationName.Trim().ToLowerInvariant())
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct()
                    .ToList();

                activePrescriptionsCount = activeMeds.Count;
                foreach (var med in activeMeds)
                {
                    if (!allMedications.Contains(med))
                    {
                        allMedications.Add(med);
                    }
                }
            }

            var ddiList = new List<DrugInteractionAlertItem>();
            var allergyList = new List<AllergyCrossReactionAlertItem>();

            // 1. Clinical DDI Matrix Screening
            CheckDdi(allMedications, "warfarin", "aspirin", "Major", "Concurrent use significantly increases major gastrointestinal and systemic bleeding risk.", "Monitor INR closely, reduce dosage, or consider gastroprotective PPI.", ddiList);
            CheckDdi(allMedications, "warfarin", "ibuprofen", "Major", "NSAIDs inhibit platelet aggregation and cause gastric mucosal injury with Warfarin.", "Avoid NSAID; use Paracetamol / Acetaminophen for pain relief.", ddiList);
            CheckDdi(allMedications, "warfarin", "diclofenac", "Major", "Potent NSAID antiplatelet synergy increases severe hemorrhage risk.", "Avoid co-administration; use alternative non-NSAID analgesics.", ddiList);
            CheckDdi(allMedications, "methotrexate", "ibuprofen", "Contraindicated", "NSAIDs decrease renal tubular clearance of Methotrexate, precipitating bone marrow suppression and severe toxicity.", "Co-administration strictly contraindicated.", ddiList);
            CheckDdi(allMedications, "methotrexate", "diclofenac", "Contraindicated", "Marked reduction in Methotrexate elimination resulting in fatal hematologic toxicity.", "Contraindicated; consult clinical rheumatologist/oncologist.", ddiList);
            CheckDdi(allMedications, "sildenafil", "nitroglycerin", "Contraindicated", "PDE-5 inhibitors potentiate hypotensive effects of organic nitrates, risking cardiovascular collapse.", "Co-administration strictly contraindicated within 24-48 hours.", ddiList);
            CheckDdi(allMedications, "tadalafil", "nitroglycerin", "Contraindicated", "Severe refractory hypotension and acute myocardial ischemia risk.", "Contraindicated; ensure nitrate-free interval of at least 48 hours.", ddiList);
            CheckDdi(allMedications, "clopidogrel", "omeprazole", "Moderate", "Omeprazole inhibits CYP2C19 bioactivation of Clopidogrel, attenuating antiplatelet protection.", "Switch PPI to Pantoprazole which has minimal CYP2C19 inhibition.", ddiList);
            CheckDdi(allMedications, "tramadol", "fluoxetine", "Major", "Concurrent serotonergic enhancement dramatically increases Serotonin Syndrome and seizure risk.", "Avoid combination or monitor for hyperreflexia, clonus, and agitation.", ddiList);
            CheckDdi(allMedications, "tramadol", "sertraline", "Major", "Additive serotonergic activity precipitating acute Serotonin Syndrome.", "Consider alternative non-serotonergic analgesia.", ddiList);
            CheckDdi(allMedications, "spironolactone", "lisinopril", "Major", "Combined potassium-sparing diuretic and ACE inhibitor therapy causes life-threatening hyperkalemia.", "Check baseline Serum Potassium and monitor weekly.", ddiList);
            CheckDdi(allMedications, "spironolactone", "losartan", "Major", "Additive potassium retention leading to severe cardiac arrhythmias from hyperkalemia.", "Monitor renal panel and potassium within 7 days.", ddiList);
            CheckDdi(allMedications, "ciprofloxacin", "theophylline", "Major", "Fluoroquinolone CYP1A2 inhibition elevates Theophylline serum concentration to toxic levels.", "Reduce Theophylline dose by 50% or choose Azithromycin/Levofloxacin.", ddiList);
            CheckDdi(allMedications, "clarithromycin", "simvastatin", "Major", "Potent CYP3A4 inhibition elevates Simvastatin levels, inducing severe rhabdomyolysis.", "Suspend Simvastatin during Macrolide course or switch to Rosuvastatin.", ddiList);
            CheckDdi(allMedications, "digoxin", "amiodarone", "Major", "Amiodarone reduces Digoxin renal clearance, causing digitalis toxicity (AV block, arrhythmias).", "Reduce Digoxin maintenance dose by 50% and check serum levels.", ddiList);

            // 2. Real-Time Patient Allergy Screening
            var patientAllergies = patient.Allergies?.ToList() ?? new List<PatientAllergy>();
            foreach (var allergy in patientAllergies)
            {
                var allergenLower = (allergy.Allergen ?? string.Empty).ToLowerInvariant();

                // Beta-Lactam / Penicillins
                if (allergenLower.Contains("penicillin") || allergenLower.Contains("بنسلين") || allergenLower.Contains("amoxicillin") || allergenLower.Contains("augmentin"))
                {
                    var matches = candidateLower.Where(c => c.Contains("amoxicillin") || c.Contains("augmentin") || c.Contains("ampicillin") || c.Contains("amoxil") || c.Contains("piperacillin")).ToList();
                    foreach (var m in matches)
                    {
                        allergyList.Add(new AllergyCrossReactionAlertItem(allergy.Allergen, m, "Direct IgE-Mediated Anaphylaxis Risk", "High Risk", "Do not administer. Select Macrolide (Azithromycin/Clarithromycin) or Fluoroquinolone."));
                    }

                    var cephMatches = candidateLower.Where(c => c.Contains("cephalexin") || c.Contains("cefazolin") || c.Contains("cefuroxime") || c.Contains("ceftriaxone")).ToList();
                    foreach (var cm in cephMatches)
                    {
                        allergyList.Add(new AllergyCrossReactionAlertItem(allergy.Allergen, cm, "Possible 3-5% Beta-Lactam Cross-Reactivity", "Moderate-High Risk", "Use with caution if prior reaction was mild rash; avoid if prior anaphylaxis."));
                    }
                }

                // Sulfonamides
                if (allergenLower.Contains("sulfa") || allergenLower.Contains("سلفا") || allergenLower.Contains("sulfonamide"))
                {
                    var matches = candidateLower.Where(c => c.Contains("sulfamethoxazole") || c.Contains("bactrim") || c.Contains("septrin") || c.Contains("sulfasalazine") || c.Contains("celecoxib")).ToList();
                    foreach (var m in matches)
                    {
                        allergyList.Add(new AllergyCrossReactionAlertItem(allergy.Allergen, m, "Cutaneous Hypersensitivity / Stevens-Johnson Syndrome", "High Risk", "Contraindicated. Switch to alternative non-sulfonamide antimicrobial."));
                    }
                }

                // NSAIDs / Aspirin
                if (allergenLower.Contains("aspirin") || allergenLower.Contains("nsaid") || allergenLower.Contains("اسبرين") || allergenLower.Contains("بروفين"))
                {
                    var matches = candidateLower.Where(c => c.Contains("aspirin") || c.Contains("ibuprofen") || c.Contains("diclofenac") || c.Contains("voltaren") || c.Contains("ketorolac") || c.Contains("naproxen")).ToList();
                    foreach (var m in matches)
                    {
                        allergyList.Add(new AllergyCrossReactionAlertItem(allergy.Allergen, m, "AERD / Bronchospasm & Angioedema Risk", "High Risk", "Contraindicated. Use Paracetamol or topical analgesics."));
                    }
                }

                // Opioids
                if (allergenLower.Contains("codeine") || allergenLower.Contains("tramadol") || allergenLower.Contains("morphine") || allergenLower.Contains("مورفين"))
                {
                    var matches = candidateLower.Where(c => c.Contains("tramadol") || c.Contains("codeine") || c.Contains("morphine") || c.Contains("fentanyl") || c.Contains("oxycodone")).ToList();
                    foreach (var m in matches)
                    {
                        allergyList.Add(new AllergyCrossReactionAlertItem(allergy.Allergen, m, "Opioid Hypersensitivity & Histamine Release", "High Risk", "Contraindicated. Use non-opioid multimodal analgesia."));
                    }
                }
            }

            var hasContra = ddiList.Any(d => d.Severity == "Contraindicated") || allergyList.Any(a => a.Severity == "High Risk");
            var hasMajor = ddiList.Any(d => d.Severity == "Major");

            return Result.Success(new RealTimeMedicationScreeningResponse(
                PatientId: patient.PatientId,
                PatientName: patient.User?.FullName ?? "Unknown",
                KnownAllergiesCount: patientAllergies.Count,
                ActiveMedicationsCount: activePrescriptionsCount,
                HasContraindications: hasContra,
                HasMajorInteractions: hasMajor,
                HasAllergyAlerts: allergyList.Any(),
                DrugInteractions: ddiList,
                AllergyAlerts: allergyList
            ));
        }

        private static void CheckDdi(List<string> medList, string drugA, string drugB, string severity, string mechanism, string recommendation, List<DrugInteractionAlertItem> list)
        {
            var matchA = medList.FirstOrDefault(m => m.Contains(drugA));
            var matchB = medList.FirstOrDefault(m => m.Contains(drugB));

            if (matchA != null && matchB != null && matchA != matchB)
            {
                if (!list.Any(i => (i.DrugA == matchA && i.DrugB == matchB) || (i.DrugA == matchB && i.DrugB == matchA)))
                {
                    list.Add(new DrugInteractionAlertItem(
                        DrugA: matchA,
                        DrugB: matchB,
                        Severity: severity,
                        Mechanism: mechanism,
                        ClinicalRecommendation: recommendation
                    ));
                }
            }
        }

        #endregion
    }
}

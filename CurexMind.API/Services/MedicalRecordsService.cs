using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Contracts.MedicalRecords;
using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Contracts.Patient.Responses;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CurexMind.API.Services
{
    public class MedicalRecordsService : IMedicalRecordsService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MedicalRecordsService> _logger;

        public MedicalRecordsService(
            ApplicationDbContext context,
            ILogger<MedicalRecordsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Unified Central EHR

        public async Task<Result<UnifiedEhrResponse>> GetUnifiedEhrAsync(Guid patientId, string accessedByUserId, string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .Include(p => p.EmergencyContacts)
                .Include(p => p.Allergies)
                .Include(p => p.Conditions)
                .Include(p => p.VitalSignsRecords)
                .Include(p => p.Documents)
                .FirstOrDefaultAsync(p => p.PatientId == patientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<UnifiedEhrResponse>(MedicalRecordErrors.PatientNotFound);
            }

            // Log access for audit trail
            await LogAuditEntryAsync(patientId, accessedByUserId, "ViewedUnifiedEHR", ipAddress, userAgent, "Physician EHR view", cancellationToken);

            // Fetch clinical encounters
            var encounters = await _context.ClinicalEncounters
                .Where(e => e.PatientId == patientId)
                .Include(e => e.Doctor).ThenInclude(d => d!.User)
                .Include(e => e.Clinic)
                .Include(e => e.SoapNote)
                .Include(e => e.SignedOffByDoctor)
                .Include(e => e.Addendums).ThenInclude(a => a.DoctorUser)
                .Include(e => e.Prescriptions).ThenInclude(p => p.Items)
                .Include(e => e.DiagnosticOrders).ThenInclude(d => d.Items)
                .OrderByDescending(e => e.EncounterDate)
                .ToListAsync(cancellationToken);

            // Fetch prescriptions
            var prescriptions = await _context.Prescriptions
                .Where(p => p.PatientId == patientId)
                .Include(p => p.Doctor).ThenInclude(d => d!.User)
                .Include(p => p.Items)
                .OrderByDescending(p => p.IssueDate)
                .ToListAsync(cancellationToken);

            // Fetch diagnostic orders
            var diagnosticOrders = await _context.DiagnosticOrders
                .Where(d => d.PatientId == patientId)
                .Include(d => d.Doctor).ThenInclude(d => d!.User)
                .Include(d => d.Items)
                .OrderByDescending(d => d.OrderedDate)
                .ToListAsync(cancellationToken);

            // Fetch active risk alerts
            var riskAlerts = await _context.PatientRiskAlerts
                .Where(r => r.PatientId == patientId && r.IsActive)
                .Include(r => r.RecordedByStaff)
                .Include(r => r.ResolvedByStaff)
                .OrderByDescending(r => r.Severity)
                .ToListAsync(cancellationToken);

            // Outstanding balance
            var unpaidInvoices = await _context.Invoices
                .Where(i => i.PatientId == patientId && i.Status != InvoiceStatus.Paid)
                .ToListAsync(cancellationToken);
            var balanceDue = unpaidInvoices.Sum(i => i.FinalAmountEGP - i.PaidAmountEGP);

            var primaryContact = patient.EmergencyContacts.FirstOrDefault(c => c.IsPrimary) ?? patient.EmergencyContacts.FirstOrDefault();

            var mappedEncounters = encounters.Select(MapEncounterToResponse).ToList();
            var mappedPrescriptions = prescriptions.Select(p => MapPrescriptionToResponse(p, patient.User?.FullName, p.Doctor?.FullName ?? p.Doctor?.User?.FullName)).ToList();
            var mappedOrders = diagnosticOrders.Select(d => MapDiagnosticOrderToResponse(d, patient.User?.FullName, d.Doctor?.FullName ?? d.Doctor?.User?.FullName)).ToList();
            var mappedAlerts = riskAlerts.Select(MapRiskAlertToResponse).ToList();

            var mappedAllergies = patient.Allergies.Select(a => new PatientAllergyResponse(
                a.Id, a.PatientId, a.Allergen, a.AllergenType, a.Severity, a.Reaction, a.DiagnosedDate, a.Notes
            )).ToList();

            var mappedConditions = patient.Conditions.Select(c => new PatientConditionResponse(
                c.Id, c.PatientId, c.ConditionName, c.ICD10Code, c.Status, c.DiagnosedDate, c.Notes
            )).ToList();

            var mappedVitals = patient.VitalSignsRecords.OrderByDescending(v => v.RecordedAt).Select(v => new VitalSignsResponse(
                v.Id, v.PatientId, v.AppointmentId, v.RecordedByStaffId, v.RecordedByStaff?.FullName, v.RecordedAt, v.SystolicBP, v.DiastolicBP, v.HeartRate, v.RespiratoryRate, v.TemperatureCelsius, v.OxygenSaturation, v.HeightCm, v.WeightKg, v.Bmi, v.BloodGlucoseMgDl, v.Notes
            )).ToList();

            var mappedDocs = patient.Documents.Select(d => new PatientDocumentResponse(
                d.Id, d.PatientId, d.Title, d.Category, d.FileName, d.ContentType, d.FileSizeBytes, d.UploadedByUserId, d.UploadedByUser?.FullName, d.CreatedOn, d.Notes
            )).ToList();

            var metrics = new EhrSummaryMetrics(
                TotalEncounters: encounters.Count,
                TotalPrescriptions: prescriptions.Count,
                TotalLabRadiologyOrders: diagnosticOrders.Count,
                TotalRecordedVitals: patient.VitalSignsRecords.Count,
                TotalUploadedDocuments: patient.Documents.Count,
                TotalOutstandingBalance: balanceDue
            );

            return Result.Success(new UnifiedEhrResponse(
                PatientId: patient.PatientId,
                MedicalRecordNumber: patient.MedicalRecordNumber,
                FullName: patient.User?.FullName ?? "Unknown",
                PhoneNumber: patient.User?.PhoneNumber ?? string.Empty,
                Email: patient.User?.Email,
                Gender: patient.Gender,
                DateOfBirth: patient.DateOfBirth,
                Age: CalculateAge(patient.DateOfBirth),
                BloodType: patient.BloodType,
                NationalId: patient.NationalId,
                PassportNumber: patient.PassportNumber,
                Address: patient.Address,
                City: patient.City,
                Governorate: patient.Governorate,
                EmergencyContactName: primaryContact?.FullName,
                EmergencyContactPhone: primaryContact?.PhoneNumber,
                ActiveRiskAlerts: mappedAlerts,
                Allergies: mappedAllergies,
                ChronicConditions: mappedConditions,
                RecentEncounters: mappedEncounters,
                RecentPrescriptions: mappedPrescriptions,
                RecentDiagnosticOrders: mappedOrders,
                RecentVitalSigns: mappedVitals,
                Documents: mappedDocs,
                Metrics: metrics
            ));
        }

        #endregion

        #region ICD-10 Diagnosis History

        public async Task<Result<IReadOnlyList<Icd10DiagnosisHistoryItem>>> GetIcd10DiagnosisHistoryAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<Icd10DiagnosisHistoryItem>>(MedicalRecordErrors.PatientNotFound);
            }

            var encounters = await _context.ClinicalEncounters
                .Where(e => e.PatientId == patientId && !string.IsNullOrWhiteSpace(e.PrimaryDiagnosisCode))
                .Include(e => e.Doctor).ThenInclude(d => d!.User)
                .Include(e => e.Clinic)
                .OrderByDescending(e => e.EncounterDate)
                .ToListAsync(cancellationToken);

            var chronicCodes = await _context.PatientConditions
                .Where(c => c.PatientId == patientId && !string.IsNullOrWhiteSpace(c.ICD10Code))
                .Select(c => c.ICD10Code!.ToLower())
                .ToListAsync(cancellationToken);

            var list = encounters.Select(e => new Icd10DiagnosisHistoryItem(
                EncounterId: e.Id,
                DiagnosisDate: e.EncounterDate,
                DiagnosisCode: e.PrimaryDiagnosisCode!,
                DiagnosisName: e.PrimaryDiagnosisName ?? "Unspecified Diagnosis",
                DiagnosisNotes: e.DiagnosisNotes,
                DoctorName: e.Doctor?.FullName ?? e.Doctor?.User?.FullName ?? "Unknown",
                ClinicName: e.Clinic?.Name ?? "Unknown",
                IsChronicCondition: chronicCodes.Contains(e.PrimaryDiagnosisCode!.ToLower())
            )).ToList();

            return Result.Success<IReadOnlyList<Icd10DiagnosisHistoryItem>>(list);
        }

        #endregion

        #region Vital Signs Time-Series & Trends Analysis

        public async Task<Result<VitalSignsAnalyticsResponse>> GetVitalSignsAnalyticsAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<VitalSignsAnalyticsResponse>(MedicalRecordErrors.PatientNotFound);
            }

            var vitals = await _context.VitalSignsRecords
                .Where(v => v.PatientId == patientId)
                .OrderBy(v => v.RecordedAt)
                .ToListAsync(cancellationToken);

            if (vitals.Count == 0)
            {
                return Result.Success(new VitalSignsAnalyticsResponse(
                    patientId, 0, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, false, false, false, false, Array.Empty<VitalSignTimeSeriesPoint>()
                ));
            }

            var sbpList = vitals.Select(v => v.SystolicBP).ToList();
            var dbpList = vitals.Select(v => v.DiastolicBP).ToList();
            var hrList = vitals.Select(v => v.HeartRate).ToList();
            var tempList = vitals.Select(v => v.TemperatureCelsius).ToList();
            var spo2List = vitals.Where(v => v.OxygenSaturation.HasValue).Select(v => v.OxygenSaturation!.Value).ToList();

            var latest = vitals.Last();

            var timeSeries = vitals.Select(v => new VitalSignTimeSeriesPoint(
                v.Id, v.RecordedAt, v.SystolicBP, v.DiastolicBP, v.HeartRate, v.TemperatureCelsius, v.RespiratoryRate, v.OxygenSaturation, v.Bmi
            )).ToList();

            return Result.Success(new VitalSignsAnalyticsResponse(
                PatientId: patientId,
                TotalReadings: vitals.Count,
                FirstRecordedDate: vitals.First().RecordedAt,
                LastRecordedDate: latest.RecordedAt,
                MinSystolicBp: sbpList.Count != 0 ? sbpList.Min() : null,
                MaxSystolicBp: sbpList.Count != 0 ? sbpList.Max() : null,
                AvgSystolicBp: sbpList.Count != 0 ? Math.Round(sbpList.Average(), 1) : null,
                MinDiastolicBp: dbpList.Count != 0 ? dbpList.Min() : null,
                MaxDiastolicBp: dbpList.Count != 0 ? dbpList.Max() : null,
                AvgDiastolicBp: dbpList.Count != 0 ? Math.Round(dbpList.Average(), 1) : null,
                MinHeartRate: hrList.Count != 0 ? hrList.Min() : null,
                MaxHeartRate: hrList.Count != 0 ? hrList.Max() : null,
                AvgHeartRate: hrList.Count != 0 ? Math.Round(hrList.Average(), 1) : null,
                MinTemperature: tempList.Count != 0 ? tempList.Min() : null,
                MaxTemperature: tempList.Count != 0 ? tempList.Max() : null,
                AvgTemperature: tempList.Count != 0 ? Math.Round(tempList.Average(), 1) : null,
                MinOxygenSaturation: spo2List.Count != 0 ? spo2List.Min() : null,
                MaxOxygenSaturation: spo2List.Count != 0 ? spo2List.Max() : null,
                AvgOxygenSaturation: spo2List.Count != 0 ? Math.Round(spo2List.Average(), 1) : null,
                LatestBmi: latest.Bmi,
                HasHypertensiveReadings: sbpList.Any(s => s >= 140) || dbpList.Any(d => d >= 90),
                HasFeverSpikes: tempList.Any(t => t >= 38.3m),
                HasTachycardia: hrList.Any(h => h >= 100),
                HasHypoxemia: spo2List.Any(s => s < 95),
                TimeSeries: timeSeries
            ));
        }

        #endregion

        #region Medical Records Export (JSON / HTML)

        public async Task<Result<MedicalRecordExportResponse>> ExportMedicalRecordAsync(Guid patientId, string accessedByUserId, string format = "JSON", string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default)
        {
            var ehrResult = await GetUnifiedEhrAsync(patientId, accessedByUserId, ipAddress, userAgent, cancellationToken);
            if (!ehrResult.IsSuccess)
            {
                return Result.Failure<MedicalRecordExportResponse>(ehrResult.Error);
            }

            var ehr = ehrResult.Value;
            var user = await _context.Users.FindAsync([accessedByUserId], cancellationToken);
            var generatedBy = user?.FullName ?? "Medical Records Officer";

            await LogAuditEntryAsync(patientId, accessedByUserId, "ExportedMedicalRecord", ipAddress, userAgent, $"Export format: {format}", cancellationToken);

            string content;
            if (format.Equals("JSON", StringComparison.OrdinalIgnoreCase))
            {
                content = JsonSerializer.Serialize(ehr, new JsonSerializerOptions { WriteIndented = true });
            }
            else if (format.Equals("HTML", StringComparison.OrdinalIgnoreCase))
            {
                content = GenerateHtmlMedicalRecord(ehr, generatedBy);
            }
            else
            {
                return Result.Failure<MedicalRecordExportResponse>(MedicalRecordErrors.InvalidExportFormat);
            }

            return Result.Success(new MedicalRecordExportResponse(
                PatientId: patientId,
                MedicalRecordNumber: ehr.MedicalRecordNumber,
                PatientName: ehr.FullName,
                ExportFormat: format.ToUpper(),
                GeneratedAt: DateTime.UtcNow,
                GeneratedBy: generatedBy,
                Content: content
            ));
        }

        #endregion

        #region Access Audit Logging

        public async Task<Result<IReadOnlyList<MedicalRecordAuditLogResponse>>> GetAccessAuditLogsAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<MedicalRecordAuditLogResponse>>(MedicalRecordErrors.PatientNotFound);
            }

            var logs = await _context.MedicalRecordAuditLogs
                .Where(l => l.PatientId == patientId)
                .Include(l => l.AccessedByUser)
                .OrderByDescending(l => l.AccessedAt)
                .Take(100)
                .ToListAsync(cancellationToken);

            var list = logs.Select(l => new MedicalRecordAuditLogResponse(
                Id: l.Id,
                PatientId: l.PatientId,
                AccessedByUserId: l.AccessedByUserId,
                AccessedByName: l.AccessedByUser?.FullName ?? "System User",
                Action: l.Action,
                AccessedAt: l.AccessedAt,
                IpAddress: l.IpAddress,
                UserAgent: l.UserAgent,
                AccessReason: l.AccessReason
            )).ToList();

            return Result.Success<IReadOnlyList<MedicalRecordAuditLogResponse>>(list);
        }

        #endregion

        #region Clinical Risk Alerts

        public async Task<Result<IReadOnlyList<PatientRiskAlertResponse>>> GetPatientRiskAlertsAsync(Guid patientId, bool activeOnly = true, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<IReadOnlyList<PatientRiskAlertResponse>>(MedicalRecordErrors.PatientNotFound);
            }

            var query = _context.PatientRiskAlerts
                .Where(r => r.PatientId == patientId)
                .Include(r => r.RecordedByStaff)
                .Include(r => r.ResolvedByStaff)
                .AsQueryable();

            if (activeOnly)
            {
                query = query.Where(r => r.IsActive);
            }

            var alerts = await query.OrderByDescending(r => r.Severity).ThenByDescending(r => r.RecordedAt).ToListAsync(cancellationToken);
            var list = alerts.Select(MapRiskAlertToResponse).ToList();

            return Result.Success<IReadOnlyList<PatientRiskAlertResponse>>(list);
        }

        public async Task<Result<PatientRiskAlertResponse>> CreatePatientRiskAlertAsync(Guid patientId, string staffUserId, CreatePatientRiskAlertRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId, cancellationToken))
            {
                return Result.Failure<PatientRiskAlertResponse>(MedicalRecordErrors.PatientNotFound);
            }

            var staff = await _context.Users.FindAsync([staffUserId], cancellationToken);

            var alert = new PatientRiskAlert
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                AlertType = request.AlertType,
                Severity = request.Severity,
                Description = request.Description.Trim(),
                IsActive = true,
                RecordedByStaffId = staffUserId,
                RecordedAt = DateTime.UtcNow
            };

            await _context.PatientRiskAlerts.AddAsync(alert, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await LogAuditEntryAsync(patientId, staffUserId, "CreatedRiskAlert", null, null, $"Created risk alert: {request.AlertType}", cancellationToken);

            return Result.Success(MapRiskAlertToResponse(alert));
        }

        public async Task<Result<PatientRiskAlertResponse>> ResolvePatientRiskAlertAsync(Guid alertId, string staffUserId, ResolvePatientRiskAlertRequest request, CancellationToken cancellationToken = default)
        {
            var alert = await _context.PatientRiskAlerts
                .Include(r => r.RecordedByStaff)
                .FirstOrDefaultAsync(r => r.Id == alertId, cancellationToken);

            if (alert == null)
            {
                return Result.Failure<PatientRiskAlertResponse>(MedicalRecordErrors.RiskAlertNotFound);
            }

            if (!alert.IsActive)
            {
                return Result.Failure<PatientRiskAlertResponse>(MedicalRecordErrors.RiskAlertAlreadyResolved);
            }

            var staff = await _context.Users.FindAsync([staffUserId], cancellationToken);

            alert.IsActive = false;
            alert.ResolvedAt = DateTime.UtcNow;
            alert.ResolvedByStaffId = staffUserId;
            alert.ResolutionNotes = request.ResolutionNotes.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            await LogAuditEntryAsync(alert.PatientId, staffUserId, "ResolvedRiskAlert", null, null, $"Resolved risk alert {alertId}", cancellationToken);

            return Result.Success(MapRiskAlertToResponse(alert));
        }

        #endregion

        #region Private Helpers

        private async Task LogAuditEntryAsync(Guid patientId, string userId, string action, string? ip, string? userAgent, string? reason, CancellationToken cancellationToken)
        {
            try
            {
                var audit = new MedicalRecordAuditLog
                {
                    Id = Guid.NewGuid(),
                    PatientId = patientId,
                    AccessedByUserId = userId,
                    Action = action,
                    AccessedAt = DateTime.UtcNow,
                    IpAddress = ip,
                    UserAgent = userAgent,
                    AccessReason = reason
                };

                await _context.MedicalRecordAuditLogs.AddAsync(audit, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to write medical record access audit log for Patient: {PatientId}", patientId);
            }
        }

        private static ClinicalEncounterResponse MapEncounterToResponse(ClinicalEncounter e)
        {
            var soapDto = e.SoapNote != null
                ? new SoapNoteDto(e.SoapNote.Subjective, e.SoapNote.Objective, e.SoapNote.Assessment, e.SoapNote.Plan)
                : null;

            var addendums = e.Addendums
                .OrderBy(a => a.AddedAt)
                .Select(a => new EncounterAddendumResponse(
                    a.Id, a.EncounterId, a.DoctorId, a.DoctorUser?.FullName, a.Note, a.AddedAt
                )).ToList();

            var prescriptions = e.Prescriptions
                .Select(p => MapPrescriptionToResponse(p, e.Patient?.User?.FullName, e.Doctor?.FullName ?? e.Doctor?.User?.FullName))
                .ToList();

            var diagnosticOrders = e.DiagnosticOrders
                .Select(d => MapDiagnosticOrderToResponse(d, e.Patient?.User?.FullName, e.Doctor?.FullName ?? e.Doctor?.User?.FullName))
                .ToList();

            return new ClinicalEncounterResponse(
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
            );
        }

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
                    i.Id, i.MedicationName, i.Form, i.Strength, i.Frequency, i.Route, i.DurationDays, i.Quantity, i.Instructions, i.AllergyWarning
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
                    i.Id, i.TestCode, i.TestName, i.Status, i.ResultSummary, i.Notes
                )).ToList()
            );
        }

        private static PatientRiskAlertResponse MapRiskAlertToResponse(PatientRiskAlert r)
        {
            return new PatientRiskAlertResponse(
                r.Id,
                r.PatientId,
                r.AlertType,
                r.Severity,
                r.Description,
                r.IsActive,
                r.RecordedByStaffId,
                r.RecordedByStaff?.FullName,
                r.RecordedAt,
                r.ResolvedAt,
                r.ResolvedByStaff?.FullName,
                r.ResolutionNotes
            );
        }

        private static string GenerateHtmlMedicalRecord(UnifiedEhrResponse ehr, string generatedBy)
        {
            return $@"<!DOCTYPE html>
<html>
<head>
<title>Medical Record — {ehr.FullName} ({ehr.MedicalRecordNumber})</title>
<style>
body {{ font-family: Arial, sans-serif; margin: 40px; color: #333; }}
h1, h2, h3 {{ color: #1e3a8a; }}
.header {{ border-bottom: 2px solid #1e3a8a; padding-bottom: 15px; margin-bottom: 20px; }}
.section {{ margin-bottom: 25px; }}
table {{ width: 100%; border-collapse: collapse; margin-top: 10px; }}
th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
th {{ background-color: #f1f5f9; }}
.alert {{ background-color: #fee2e2; border-left: 4px solid #ef4444; padding: 10px; margin: 10px 0; }}
</style>
</head>
<body>
<div class='header'>
<h1>CurexMind Medical Center</h1>
<h2>Official Electronic Medical Record</h2>
<p>Generated On: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC | Prepared By: {generatedBy}</p>
</div>
<div class='section'>
<h3>Patient Information</h3>
<p><strong>Name:</strong> {ehr.FullName} | <strong>MRN:</strong> {ehr.MedicalRecordNumber} | <strong>Gender:</strong> {ehr.Gender} | <strong>Age:</strong> {ehr.Age} | <strong>Blood Type:</strong> {ehr.BloodType}</p>
<p><strong>National ID:</strong> {ehr.NationalId ?? "N/A"} | <strong>Phone:</strong> {ehr.PhoneNumber} | <strong>City:</strong> {ehr.City ?? "N/A"}</p>
</div>
{(ehr.ActiveRiskAlerts.Count > 0 ? $"<div class='section'><h3>⚠️ Active Clinical Risk Alerts</h3>" + string.Join("", ehr.ActiveRiskAlerts.Select(a => $"<div class='alert'><strong>[{a.Severity}] {a.AlertType}:</strong> {a.Description}</div>")) + "</div>" : "")}
<div class='section'>
<h3>Documented Allergies</h3>
{(ehr.Allergies.Count > 0 ? "<ul>" + string.Join("", ehr.Allergies.Select(a => $"<li><strong>{a.Allergen}</strong> ({a.Severity}) — {a.Reaction}</li>")) + "</ul>" : "<p>No known documented allergies.</p>")}
</div>
<div class='section'>
<h3>Chronic Conditions</h3>
{(ehr.ChronicConditions.Count > 0 ? "<ul>" + string.Join("", ehr.ChronicConditions.Select(c => $"<li><strong>{c.ConditionName}</strong> (ICD-10: {c.ICD10Code ?? "N/A"}) — Status: {c.Status}</li>")) + "</ul>" : "<p>No chronic conditions recorded.</p>")}
</div>
<div class='section'>
<h3>Clinical Encounters ({ehr.RecentEncounters.Count})</h3>
{(ehr.RecentEncounters.Count > 0 ? "<table><thead><tr><th>Date</th><th>Doctor</th><th>Clinic</th><th>Diagnosis</th><th>Chief Complaint</th></tr></thead><tbody>" +
string.Join("", ehr.RecentEncounters.Select(e => $"<tr><td>{e.EncounterDate:yyyy-MM-dd}</td><td>{e.DoctorName}</td><td>{e.ClinicName}</td><td>{e.PrimaryDiagnosisName ?? "N/A"}</td><td>{e.ChiefComplaint}</td></tr>")) +
"</tbody></table>" : "<p>No past clinical encounters.</p>")}
</div>
</body>
</html>";
        }

        private static int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }

        #endregion
    }
}

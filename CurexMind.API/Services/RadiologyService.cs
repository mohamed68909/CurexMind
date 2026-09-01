using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Radiology;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class RadiologyService : IRadiologyService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RadiologyService> _logger;

        public RadiologyService(
            ApplicationDbContext context,
            ILogger<RadiologyService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Modality Worklist & Study Scheduling

        public async Task<Result<RadiologyStudyResponse>> ScheduleStudyAsync(ScheduleRadiologyStudyRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<RadiologyStudyResponse>(InpatientErrors.PatientNotFound);
            }

            Room? room = null;
            if (request.RoomId.HasValue)
            {
                room = await _context.Rooms.FindAsync([request.RoomId.Value], cancellationToken);
            }

            var monthPrefix = $"RAD-{DateTime.UtcNow:yyyyMM}-";
            var countThisMonth = await _context.RadiologyStudies
                .IgnoreQueryFilters()
                .CountAsync(s => s.AccessionNumber.StartsWith(monthPrefix), cancellationToken);

            var accessionNumber = $"{monthPrefix}{(countThisMonth + 1):D5}";

            var study = new RadiologyStudy
            {
                Id = Guid.CreateVersion7(),
                AccessionNumber = accessionNumber,
                PatientId = request.PatientId,
                DiagnosticOrderId = request.DiagnosticOrderId,
                ModalityType = request.ModalityType,
                StudyDescription = request.StudyDescription.Trim(),
                RoomId = request.RoomId,
                ScheduledAt = request.ScheduledAt,
                Priority = request.Priority,
                Status = RadiologyStudyStatus.Scheduled
            };

            await _context.RadiologyStudies.AddAsync(study, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapStudyToResponse(study, patient.User?.FullName, patient.MedicalRecordNumber, room?.RoomNumber, room?.Name, null));
        }

        public async Task<Result<IReadOnlyList<RadiologyStudyResponse>>> GetModalityWorklistAsync(ModalityWorklistFilterRequest filter, CancellationToken cancellationToken = default)
        {
            var query = _context.RadiologyStudies
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .Include(s => s.Room)
                .Include(s => s.PerformedByRadiographer)
                .AsQueryable();

            if (filter.ModalityType.HasValue)
            {
                query = query.Where(s => s.ModalityType == filter.ModalityType.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(s => s.Status == filter.Status.Value);
            }

            if (filter.Date.HasValue)
            {
                var targetDate = filter.Date.Value.Date;
                var nextDate = targetDate.AddDays(1);
                query = query.Where(s => s.ScheduledAt >= targetDate && s.ScheduledAt < nextDate);
            }

            var studies = await query
                .OrderBy(s => s.ScheduledAt)
                .ToListAsync(cancellationToken);

            var list = studies.Select(s => MapStudyToResponse(
                s,
                s.Patient?.User?.FullName,
                s.Patient?.MedicalRecordNumber ?? string.Empty,
                s.Room?.RoomNumber,
                s.Room?.Name,
                s.PerformedByRadiographer?.FullName
            )).ToList();

            return Result.Success<IReadOnlyList<RadiologyStudyResponse>>(list);
        }

        public async Task<Result<RadiologyStudyResponse>> GetStudyByIdAsync(Guid studyId, CancellationToken cancellationToken = default)
        {
            var study = await _context.RadiologyStudies
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .Include(s => s.Room)
                .Include(s => s.PerformedByRadiographer)
                .FirstOrDefaultAsync(s => s.Id == studyId, cancellationToken);

            if (study == null)
            {
                return Result.Failure<RadiologyStudyResponse>(RadiologyErrors.StudyNotFound);
            }

            return Result.Success(MapStudyToResponse(
                study,
                study.Patient?.User?.FullName,
                study.Patient?.MedicalRecordNumber ?? string.Empty,
                study.Room?.RoomNumber,
                study.Room?.Name,
                study.PerformedByRadiographer?.FullName
            ));
        }

        #endregion

        #region Radiographer Acquisition & DICOM Viewer URL

        public async Task<Result<RadiologyStudyResponse>> AcquireStudyAsync(Guid studyId, string radiographerUserId, AcquireStudyRequest request, CancellationToken cancellationToken = default)
        {
            var study = await _context.RadiologyStudies
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .Include(s => s.Room)
                .FirstOrDefaultAsync(s => s.Id == studyId, cancellationToken);

            if (study == null)
            {
                return Result.Failure<RadiologyStudyResponse>(RadiologyErrors.StudyNotFound);
            }

            if (study.Status == RadiologyStudyStatus.Acquired || study.Status == RadiologyStudyStatus.Reported)
            {
                return Result.Failure<RadiologyStudyResponse>(RadiologyErrors.StudyAlreadyAcquired);
            }

            var radiographer = await _context.Users.FindAsync([radiographerUserId], cancellationToken);

            study.StudyInstanceUid = string.IsNullOrWhiteSpace(request.StudyInstanceUid)
                ? $"1.2.840.10008.5.1.4.1.1.{DateTime.UtcNow.Ticks}"
                : request.StudyInstanceUid.Trim();

            study.SeriesCount = request.SeriesCount;
            study.InstanceCount = request.InstanceCount;
            study.RadiationDoseDlp = request.RadiationDoseDlp;
            study.DicomViewerUrl = string.IsNullOrWhiteSpace(request.DicomViewerUrl)
                ? $"https://pacs.curexmind.local/viewer/{study.AccessionNumber}"
                : request.DicomViewerUrl.Trim();

            study.Status = RadiologyStudyStatus.Acquired;
            study.AcquiredAt = DateTime.UtcNow;
            study.PerformedByRadiographerId = radiographerUserId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(MapStudyToResponse(
                study,
                study.Patient?.User?.FullName,
                study.Patient?.MedicalRecordNumber ?? string.Empty,
                study.Room?.RoomNumber,
                study.Room?.Name,
                radiographer?.FullName
            ));
        }

        #endregion

        #region Radiologist Structured Reporting & RADS Classification

        public async Task<Result<RadiologyReportResponse>> CreateReportAsync(Guid studyId, string radiologistUserId, CreateRadiologyReportRequest request, CancellationToken cancellationToken = default)
        {
            var study = await _context.RadiologyStudies
                .Include(s => s.Report)
                .FirstOrDefaultAsync(s => s.Id == studyId, cancellationToken);

            if (study == null)
            {
                return Result.Failure<RadiologyReportResponse>(RadiologyErrors.StudyNotFound);
            }

            if (study.Report != null)
            {
                return Result.Failure<RadiologyReportResponse>(RadiologyErrors.ReportAlreadyExists);
            }

            var radiologist = await _context.Users.FindAsync([radiologistUserId], cancellationToken);

            var report = new RadiologyReport
            {
                Id = Guid.NewGuid(),
                RadiologyStudyId = studyId,
                ClinicalIndication = request.ClinicalIndication.Trim(),
                Technique = request.Technique.Trim(),
                ComparisonStudy = request.ComparisonStudy?.Trim(),
                Findings = request.Findings.Trim(),
                Impression = request.Impression.Trim(),
                RadsClassificationType = request.RadsClassificationType,
                RadsScore = request.RadsScore?.Trim(),
                IsCriticalFinding = request.IsCriticalFinding,
                CriticalFindingDescription = request.CriticalFindingDescription?.Trim(),
                ReportedByRadiologistId = radiologistUserId,
                ReportedAt = DateTime.UtcNow
            };

            await _context.RadiologyReports.AddAsync(report, cancellationToken);

            if (request.IsCriticalFinding)
            {
                var alert = new RadiologyCriticalAlert
                {
                    Id = Guid.NewGuid(),
                    RadiologyStudyId = studyId,
                    CriticalFinding = request.CriticalFindingDescription?.Trim() ?? request.Impression.Trim(),
                    AlertedAt = DateTime.UtcNow
                };
                await _context.RadiologyCriticalAlerts.AddAsync(alert, cancellationToken);
            }

            study.Status = RadiologyStudyStatus.Reported;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new RadiologyReportResponse(
                Id: report.Id,
                RadiologyStudyId: report.RadiologyStudyId,
                ClinicalIndication: report.ClinicalIndication,
                Technique: report.Technique,
                ComparisonStudy: report.ComparisonStudy,
                Findings: report.Findings,
                Impression: report.Impression,
                RadsClassificationType: report.RadsClassificationType,
                RadsScore: report.RadsScore,
                IsCriticalFinding: report.IsCriticalFinding,
                CriticalFindingDescription: report.CriticalFindingDescription,
                ReportedByRadiologistName: radiologist?.FullName,
                ReportedAt: report.ReportedAt,
                Addenda: new List<RadiologyReportAddendumResponse>()
            ));
        }

        public async Task<Result<RadiologyReportResponse>> GetReportAsync(Guid studyId, CancellationToken cancellationToken = default)
        {
            var report = await _context.RadiologyReports
                .Include(r => r.ReportedByRadiologist)
                .Include(r => r.Addenda).ThenInclude(a => a.AuthoredByRadiologist)
                .FirstOrDefaultAsync(r => r.RadiologyStudyId == studyId, cancellationToken);

            if (report == null)
            {
                return Result.Failure<RadiologyReportResponse>(RadiologyErrors.ReportNotFound);
            }

            var addenda = report.Addenda.Select(a => new RadiologyReportAddendumResponse(
                Id: a.Id,
                RadiologyReportId: a.RadiologyReportId,
                AddendumText: a.AddendumText,
                AuthoredByRadiologistName: a.AuthoredByRadiologist?.FullName,
                AuthoredAt: a.AuthoredAt
            )).OrderBy(a => a.AuthoredAt).ToList();

            return Result.Success(new RadiologyReportResponse(
                Id: report.Id,
                RadiologyStudyId: report.RadiologyStudyId,
                ClinicalIndication: report.ClinicalIndication,
                Technique: report.Technique,
                ComparisonStudy: report.ComparisonStudy,
                Findings: report.Findings,
                Impression: report.Impression,
                RadsClassificationType: report.RadsClassificationType,
                RadsScore: report.RadsScore,
                IsCriticalFinding: report.IsCriticalFinding,
                CriticalFindingDescription: report.CriticalFindingDescription,
                ReportedByRadiologistName: report.ReportedByRadiologist?.FullName,
                ReportedAt: report.ReportedAt,
                Addenda: addenda
            ));
        }

        #endregion

        #region Radiologist Addendum Workflow

        public async Task<Result<RadiologyReportAddendumResponse>> AddReportAddendumAsync(Guid reportId, string radiologistUserId, AddRadiologyAddendumRequest request, CancellationToken cancellationToken = default)
        {
            var report = await _context.RadiologyReports.FindAsync([reportId], cancellationToken);
            if (report == null)
            {
                return Result.Failure<RadiologyReportAddendumResponse>(RadiologyErrors.ReportNotFound);
            }

            var radiologist = await _context.Users.FindAsync([radiologistUserId], cancellationToken);

            var addendum = new RadiologyReportAddendum
            {
                Id = Guid.NewGuid(),
                RadiologyReportId = reportId,
                AddendumText = request.AddendumText.Trim(),
                AuthoredByRadiologistId = radiologistUserId,
                AuthoredAt = DateTime.UtcNow
            };

            await _context.RadiologyReportAddenda.AddAsync(addendum, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new RadiologyReportAddendumResponse(
                Id: addendum.Id,
                RadiologyReportId: addendum.RadiologyReportId,
                AddendumText: addendum.AddendumText,
                AuthoredByRadiologistName: radiologist?.FullName,
                AuthoredAt: addendum.AuthoredAt
            ));
        }

        #endregion

        #region Critical Imaging Urgent Alerting & Acknowledgement

        public async Task<Result<RadiologyCriticalAlertResponse>> AcknowledgeCriticalAlertAsync(Guid studyId, string doctorUserId, AcknowledgeCriticalImagingAlertRequest request, CancellationToken cancellationToken = default)
        {
            var alert = await _context.RadiologyCriticalAlerts
                .FirstOrDefaultAsync(a => a.RadiologyStudyId == studyId, cancellationToken);

            if (alert == null)
            {
                return Result.Failure<RadiologyCriticalAlertResponse>(RadiologyErrors.NoCriticalAlertToAcknowledge);
            }

            var doctor = await _context.Users.FindAsync([doctorUserId], cancellationToken);

            alert.AcknowledgedByDoctorId = doctorUserId;
            alert.AcknowledgedAt = DateTime.UtcNow;
            alert.AcknowledgeNotes = request.AcknowledgeNotes.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new RadiologyCriticalAlertResponse(
                Id: alert.Id,
                RadiologyStudyId: alert.RadiologyStudyId,
                CriticalFinding: alert.CriticalFinding,
                AlertedAt: alert.AlertedAt,
                AcknowledgedByDoctorName: doctor?.FullName,
                AcknowledgedAt: alert.AcknowledgedAt,
                AcknowledgeNotes: alert.AcknowledgeNotes
            ));
        }

        public async Task<Result<RadiologyCriticalAlertResponse>> GetCriticalAlertAsync(Guid studyId, CancellationToken cancellationToken = default)
        {
            var alert = await _context.RadiologyCriticalAlerts
                .Include(a => a.AcknowledgedByDoctor)
                .FirstOrDefaultAsync(a => a.RadiologyStudyId == studyId, cancellationToken);

            if (alert == null)
            {
                return Result.Failure<RadiologyCriticalAlertResponse>(RadiologyErrors.NoCriticalAlertToAcknowledge);
            }

            return Result.Success(new RadiologyCriticalAlertResponse(
                Id: alert.Id,
                RadiologyStudyId: alert.RadiologyStudyId,
                CriticalFinding: alert.CriticalFinding,
                AlertedAt: alert.AlertedAt,
                AcknowledgedByDoctorName: alert.AcknowledgedByDoctor?.FullName,
                AcknowledgedAt: alert.AcknowledgedAt,
                AcknowledgeNotes: alert.AcknowledgeNotes
            ));
        }

        #endregion

        #region Standardized Printable Radiology Report

        public async Task<Result<RadiologyReportPrintResponse>> GeneratePrintableReportAsync(Guid studyId, CancellationToken cancellationToken = default)
        {
            var study = await _context.RadiologyStudies
                .Include(s => s.Patient).ThenInclude(p => p!.User)
                .Include(s => s.Report).ThenInclude(r => r!.ReportedByRadiologist)
                .Include(s => s.Report).ThenInclude(r => r!.Addenda).ThenInclude(a => a.AuthoredByRadiologist)
                .FirstOrDefaultAsync(s => s.Id == studyId, cancellationToken);

            if (study == null)
            {
                return Result.Failure<RadiologyReportPrintResponse>(RadiologyErrors.StudyNotFound);
            }

            if (study.Report == null)
            {
                return Result.Failure<RadiologyReportPrintResponse>(RadiologyErrors.ReportNotFound);
            }

            var patient = study.Patient;
            var patientUser = patient?.User;
            var report = study.Report;

            int age = patient?.DateOfBirth != default
                ? DateTime.UtcNow.Year - patient.DateOfBirth.Year
                : 0;

            var addenda = report.Addenda.Select(a => new RadiologyReportAddendumResponse(
                Id: a.Id,
                RadiologyReportId: a.RadiologyReportId,
                AddendumText: a.AddendumText,
                AuthoredByRadiologistName: a.AuthoredByRadiologist?.FullName,
                AuthoredAt: a.AuthoredAt
            )).OrderBy(a => a.AuthoredAt).ToList();

            var criticalBanner = report.IsCriticalFinding
                ? $"<div style='background-color:#ffebee; border:2px solid red; padding:15px; margin:15px 0;'><strong>⚠️ CRITICAL IMAGING FINDING:</strong> {report.CriticalFindingDescription ?? report.Impression}</div>"
                : "";

            var radsBadge = report.RadsClassificationType != RadsClassificationType.None
                ? $"<p><strong>{report.RadsClassificationType} Score:</strong> {report.RadsScore}</p>"
                : "";

            var addendaHtml = addenda.Any()
                ? "<h3>Addenda</h3>" + string.Join("", addenda.Select(a => $"<div style='border-left:3px solid #0056b3; padding-left:10px; margin:10px 0;'><p><em>Addendum by {a.AuthoredByRadiologistName} at {a.AuthoredAt:yyyy-MM-dd HH:mm} UTC:</em></p><p>{a.AddendumText}</p></div>"))
                : "";

            var html = $@"
<!DOCTYPE html>
<html>
<head>
<title>Radiology Report - {study.AccessionNumber}</title>
<style>
body {{ font-family: Arial, sans-serif; margin: 30px; color: #333; line-height: 1.5; }}
.header {{ text-align: center; border-bottom: 2px solid #0056b3; padding-bottom: 10px; }}
.info-grid {{ display: grid; grid-template-columns: 1fr 1fr; margin: 20px 0; }}
.section {{ margin-top: 15px; }}
.section h4 {{ margin-bottom: 5px; color: #0056b3; text-transform: uppercase; font-size: 14px; }}
.footer {{ margin-top: 40px; border-top: 1px solid #ddd; padding-top: 15px; }}
</style>
</head>
<body>
<div class='header'>
  <h2>CurexMind Medical Center & Department of Diagnostic Radiology</h2>
  <h3>Official Diagnostic Radiology Report</h3>
  <p><strong>Accession No:</strong> {study.AccessionNumber} | <strong>Modality:</strong> {study.ModalityType} | <strong>Study:</strong> {study.StudyDescription}</p>
</div>
<div class='info-grid'>
  <div>
    <p><strong>Patient Name:</strong> {patientUser?.FullName ?? "Unknown"}</p>
    <p><strong>MRN:</strong> {patient?.MedicalRecordNumber ?? "-"}</p>
    <p><strong>Age / Gender:</strong> {age} Yrs / {patient?.Gender.ToString() ?? "-"}</p>
  </div>
  <div>
    <p><strong>Scheduled:</strong> {study.ScheduledAt:yyyy-MM-dd HH:mm} UTC</p>
    <p><strong>Acquired:</strong> {study.AcquiredAt:yyyy-MM-dd HH:mm} UTC</p>
    <p><strong>DICOM Study UID:</strong> {study.StudyInstanceUid ?? "-"}</p>
  </div>
</div>
{criticalBanner}
<div class='section'>
  <h4>Clinical Indication</h4>
  <p>{report.ClinicalIndication}</p>
</div>
<div class='section'>
  <h4>Technique</h4>
  <p>{report.Technique}</p>
</div>
<div class='section'>
  <h4>Comparison</h4>
  <p>{report.ComparisonStudy ?? "None available"}</p>
</div>
<div class='section'>
  <h4>Findings</h4>
  <p>{report.Findings}</p>
</div>
<div class='section'>
  <h4>Impression</h4>
  <p><strong>{report.Impression}</strong></p>
  {radsBadge}
</div>
{addendaHtml}
<div class='footer'>
  <p><strong>Interpreting Radiologist:</strong> {report.ReportedByRadiologist?.FullName ?? "Staff Radiologist"} (Electronically signed on {report.ReportedAt:yyyy-MM-dd HH:mm} UTC)</p>
</div>
</body>
</html>";

            return Result.Success(new RadiologyReportPrintResponse(
                StudyId: study.Id,
                AccessionNumber: study.AccessionNumber,
                PatientName: patientUser?.FullName ?? "Unknown",
                MedicalRecordNumber: patient?.MedicalRecordNumber ?? string.Empty,
                Gender: patient?.Gender.ToString() ?? "Unknown",
                Age: age,
                ModalityType: study.ModalityType,
                StudyDescription: study.StudyDescription,
                ScheduledAt: study.ScheduledAt,
                AcquiredAt: study.AcquiredAt,
                StudyInstanceUid: study.StudyInstanceUid,
                DicomViewerUrl: study.DicomViewerUrl,
                ReportedByRadiologistName: report.ReportedByRadiologist?.FullName,
                ReportedAt: report.ReportedAt,
                ClinicalIndication: report.ClinicalIndication,
                Technique: report.Technique,
                ComparisonStudy: report.ComparisonStudy,
                Findings: report.Findings,
                Impression: report.Impression,
                RadsClassificationType: report.RadsClassificationType,
                RadsScore: report.RadsScore,
                IsCriticalFinding: report.IsCriticalFinding,
                CriticalFindingDescription: report.CriticalFindingDescription,
                Addenda: addenda,
                PrintableHtmlReport: html
            ));
        }

        #endregion

        #region Private Helpers

        private static RadiologyStudyResponse MapStudyToResponse(RadiologyStudy s, string? patientName, string mrn, string? roomNumber, string? roomName, string? radiographerName)
        {
            return new RadiologyStudyResponse(
                Id: s.Id,
                AccessionNumber: s.AccessionNumber,
                BarcodeString: s.BarcodeString,
                PatientId: s.PatientId,
                PatientName: patientName ?? "Unknown Patient",
                MedicalRecordNumber: mrn,
                DiagnosticOrderId: s.DiagnosticOrderId,
                ModalityType: s.ModalityType,
                StudyDescription: s.StudyDescription,
                RoomId: s.RoomId,
                RoomNumber: roomNumber,
                RoomName: roomName,
                ScheduledAt: s.ScheduledAt,
                Priority: s.Priority,
                Status: s.Status,
                StudyInstanceUid: s.StudyInstanceUid,
                SeriesCount: s.SeriesCount,
                InstanceCount: s.InstanceCount,
                RadiationDoseDlp: s.RadiationDoseDlp,
                DicomViewerUrl: s.DicomViewerUrl,
                PerformedByRadiographerName: radiographerName,
                AcquiredAt: s.AcquiredAt
            );
        }

        #endregion
    }
}

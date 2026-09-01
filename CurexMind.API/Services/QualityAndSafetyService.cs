using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Quality;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class QualityAndSafetyService : IQualityAndSafetyService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<QualityAndSafetyService> _logger;

        public QualityAndSafetyService(
            ApplicationDbContext context,
            ILogger<QualityAndSafetyService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Patient Safety Incidents & Sentinel Events

        public async Task<Result<SafetyIncidentResponse>> ReportIncidentAsync(ReportSafetyIncidentRequest request, string reporterUserId, CancellationToken cancellationToken = default)
        {
            var monthPrefix = $"INC-{DateTime.UtcNow:yyyyMM}-";
            var countThisMonth = await _context.PatientSafetyIncidents
                .IgnoreQueryFilters()
                .CountAsync(i => i.IncidentNumber.StartsWith(monthPrefix), cancellationToken);

            var incidentNumber = $"{monthPrefix}{(countThisMonth + 1):D5}";
            var isSentinel = request.IsSentinelEvent || request.Severity == IncidentSeverity.SentinelEvent;

            var incident = new PatientSafetyIncident
            {
                Id = Guid.CreateVersion7(),
                IncidentNumber = incidentNumber,
                IncidentDate = DateTime.UtcNow,
                Category = request.Category,
                Severity = request.Severity,
                Location = request.Location.Trim(),
                PatientId = request.PatientId,
                ReportedByStaffUserId = reporterUserId,
                Description = request.Description.Trim(),
                ImmediateActionTaken = request.ImmediateActionTaken.Trim(),
                Status = isSentinel ? IncidentStatus.UnderInvestigation : IncidentStatus.Reported,
                IsSentinelEvent = isSentinel
            };

            await _context.PatientSafetyIncidents.AddAsync(incident, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetIncidentByIdAsync(incident.Id, cancellationToken);
        }

        public async Task<Result<IReadOnlyList<SafetyIncidentResponse>>> GetIncidentsAsync(CancellationToken cancellationToken = default)
        {
            var incidents = await _context.PatientSafetyIncidents
                .Include(i => i.Patient).ThenInclude(p => p!.User)
                .Include(i => i.ReportedByStaffUser)
                .Include(i => i.RootCauseAnalyses).ThenInclude(r => r.InvestigatedByStaffUser)
                .Include(i => i.CapaActions)
                .OrderByDescending(i => i.IncidentDate)
                .ToListAsync(cancellationToken);

            var responses = incidents.Select(MapIncidentToResponse).ToList();
            return Result.Success<IReadOnlyList<SafetyIncidentResponse>>(responses);
        }

        public async Task<Result<SafetyIncidentResponse>> GetIncidentByIdAsync(Guid incidentId, CancellationToken cancellationToken = default)
        {
            var incident = await _context.PatientSafetyIncidents
                .Include(i => i.Patient).ThenInclude(p => p!.User)
                .Include(i => i.ReportedByStaffUser)
                .Include(i => i.RootCauseAnalyses).ThenInclude(r => r.InvestigatedByStaffUser)
                .Include(i => i.CapaActions)
                .FirstOrDefaultAsync(i => i.Id == incidentId, cancellationToken);

            if (incident == null)
            {
                return Result.Failure<SafetyIncidentResponse>(QualityErrors.IncidentNotFound);
            }

            return Result.Success(MapIncidentToResponse(incident));
        }

        #endregion

        #region RCA & CAPA Action Management

        public async Task<Result<IncidentRcaResponse>> AddRcaAsync(Guid incidentId, AddRcaRequest request, string investigatorUserId, CancellationToken cancellationToken = default)
        {
            var incident = await _context.PatientSafetyIncidents
                .Include(i => i.RootCauseAnalyses)
                .FirstOrDefaultAsync(i => i.Id == incidentId, cancellationToken);

            if (incident == null)
            {
                return Result.Failure<IncidentRcaResponse>(QualityErrors.IncidentNotFound);
            }

            if (incident.RootCauseAnalyses.Any())
            {
                return Result.Failure<IncidentRcaResponse>(QualityErrors.RcaAlreadyExists);
            }

            var investigator = await _context.Users.FindAsync([investigatorUserId], cancellationToken);

            var rca = new IncidentRootCauseAnalysis
            {
                Id = Guid.CreateVersion7(),
                IncidentId = incidentId,
                Methodology = request.Methodology.Trim(),
                PrimaryRootCause = request.PrimaryRootCause.Trim(),
                ContributingFactors = request.ContributingFactors.Trim(),
                InvestigatedByStaffUserId = investigatorUserId,
                CompletedDate = DateTime.UtcNow
            };

            incident.Status = IncidentStatus.RcaInProgress;

            await _context.IncidentRootCauseAnalyses.AddAsync(rca, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new IncidentRcaResponse(
                Id: rca.Id,
                IncidentId: rca.IncidentId,
                Methodology: rca.Methodology,
                PrimaryRootCause: rca.PrimaryRootCause,
                ContributingFactors: rca.ContributingFactors,
                InvestigatorName: investigator?.FullName,
                CompletedDate: rca.CompletedDate
            ));
        }

        public async Task<Result<IncidentCapaResponse>> AddCapaActionAsync(Guid incidentId, AddCapaRequest request, CancellationToken cancellationToken = default)
        {
            var incident = await _context.PatientSafetyIncidents.FindAsync([incidentId], cancellationToken);
            if (incident == null)
            {
                return Result.Failure<IncidentCapaResponse>(QualityErrors.IncidentNotFound);
            }

            var capa = new CorrectivePreventiveAction
            {
                Id = Guid.CreateVersion7(),
                IncidentId = incidentId,
                ActionDescription = request.ActionDescription.Trim(),
                TargetCompletionDate = request.TargetCompletionDate,
                ResponsiblePersonName = request.ResponsiblePersonName.Trim(),
                IsImplemented = false
            };

            await _context.CorrectivePreventiveActions.AddAsync(capa, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new IncidentCapaResponse(
                Id: capa.Id,
                IncidentId: capa.IncidentId,
                ActionDescription: capa.ActionDescription,
                TargetCompletionDate: capa.TargetCompletionDate,
                ResponsiblePersonName: capa.ResponsiblePersonName,
                IsImplemented: capa.IsImplemented,
                ImplementedDate: capa.ImplementedDate,
                VerificationNotes: capa.VerificationNotes
            ));
        }

        public async Task<Result<IncidentCapaResponse>> ImplementCapaActionAsync(Guid capaId, ImplementCapaRequest request, CancellationToken cancellationToken = default)
        {
            var capa = await _context.CorrectivePreventiveActions
                .Include(c => c.Incident).ThenInclude(i => i!.CapaActions)
                .FirstOrDefaultAsync(c => c.Id == capaId, cancellationToken);

            if (capa == null)
            {
                return Result.Failure<IncidentCapaResponse>(QualityErrors.CapaNotFound);
            }

            capa.IsImplemented = true;
            capa.ImplementedDate = DateTime.UtcNow;
            capa.VerificationNotes = request.VerificationNotes.Trim();

            if (capa.Incident != null && capa.Incident.CapaActions.All(a => a.IsImplemented || a.Id == capaId))
            {
                capa.Incident.Status = IncidentStatus.CapaImplemented;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new IncidentCapaResponse(
                Id: capa.Id,
                IncidentId: capa.IncidentId,
                ActionDescription: capa.ActionDescription,
                TargetCompletionDate: capa.TargetCompletionDate,
                ResponsiblePersonName: capa.ResponsiblePersonName,
                IsImplemented: capa.IsImplemented,
                ImplementedDate: capa.ImplementedDate,
                VerificationNotes: capa.VerificationNotes
            ));
        }

        #endregion

        #region HAI Surveillance

        public async Task<Result<HaiRecordResponse>> CreateHaiRecordAsync(CreateHaiRecordRequest request, string nurseUserId, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<HaiRecordResponse>(PatientErrors.NotFound);
            }

            var nurse = await _context.Users.FindAsync([nurseUserId], cancellationToken);

            var record = new HaiSurveillanceRecord
            {
                Id = Guid.CreateVersion7(),
                PatientId = request.PatientId,
                InfectionType = request.InfectionType,
                DiagnosedDate = DateTime.UtcNow,
                PathogenIdentified = request.PathogenIdentified.Trim(),
                AntibiogramSensitivity = request.AntibiogramSensitivity.Trim(),
                DepartmentWard = request.DepartmentWard.Trim(),
                DeviceDaysCount = request.DeviceDaysCount,
                IsInfectionControlled = request.IsInfectionControlled,
                InfectionControlNurseId = nurseUserId,
                Notes = request.Notes?.Trim()
            };

            await _context.HaiSurveillanceRecords.AddAsync(record, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new HaiRecordResponse(
                Id: record.Id,
                PatientId: record.PatientId,
                PatientName: patient.User?.FullName,
                InfectionType: record.InfectionType,
                DiagnosedDate: record.DiagnosedDate,
                PathogenIdentified: record.PathogenIdentified,
                AntibiogramSensitivity: record.AntibiogramSensitivity,
                DepartmentWard: record.DepartmentWard,
                DeviceDaysCount: record.DeviceDaysCount,
                IsInfectionControlled: record.IsInfectionControlled,
                InfectionControlNurseName: nurse?.FullName,
                Notes: record.Notes
            ));
        }

        public async Task<Result<IReadOnlyList<HaiRecordResponse>>> GetHaiRecordsAsync(CancellationToken cancellationToken = default)
        {
            var records = await _context.HaiSurveillanceRecords
                .Include(r => r.Patient).ThenInclude(p => p!.User)
                .Include(r => r.InfectionControlNurse)
                .OrderByDescending(r => r.DiagnosedDate)
                .ToListAsync(cancellationToken);

            var responses = records.Select(r => new HaiRecordResponse(
                Id: r.Id,
                PatientId: r.PatientId,
                PatientName: r.Patient?.User?.FullName,
                InfectionType: r.InfectionType,
                DiagnosedDate: r.DiagnosedDate,
                PathogenIdentified: r.PathogenIdentified,
                AntibiogramSensitivity: r.AntibiogramSensitivity,
                DepartmentWard: r.DepartmentWard,
                DeviceDaysCount: r.DeviceDaysCount,
                IsInfectionControlled: r.IsInfectionControlled,
                InfectionControlNurseName: r.InfectionControlNurse?.FullName,
                Notes: r.Notes
            )).ToList();

            return Result.Success<IReadOnlyList<HaiRecordResponse>>(responses);
        }

        #endregion

        #region Antimicrobial Stewardship Program (ASP)

        public async Task<Result<AspPreAuthResponse>> RequestAspPreAuthAsync(RequestAspPreAuthRequest request, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

            if (patient == null)
            {
                return Result.Failure<AspPreAuthResponse>(PatientErrors.NotFound);
            }

            Doctor? doc = null;
            if (request.RequestedByDoctorId.HasValue)
            {
                doc = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.RequestedByDoctorId.Value, cancellationToken);
            }

            var preAuth = new AspDrugPreAuth
            {
                Id = Guid.CreateVersion7(),
                PatientId = request.PatientId,
                PrescriptionId = request.PrescriptionId,
                RestrictedDrugName = request.RestrictedDrugName.Trim(),
                RequestedByDoctorId = request.RequestedByDoctorId,
                ClinicalIndication = request.ClinicalIndication.Trim(),
                MicrobiologyCultureResult = request.MicrobiologyCultureResult?.Trim(),
                Status = AspRestrictionStatus.PendingApproval,
                ApprovedDurationDays = request.RequestedDurationDays
            };

            await _context.AspDrugPreAuths.AddAsync(preAuth, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new AspPreAuthResponse(
                Id: preAuth.Id,
                PatientId: preAuth.PatientId,
                PatientName: patient.User?.FullName,
                PrescriptionId: preAuth.PrescriptionId,
                RestrictedDrugName: preAuth.RestrictedDrugName,
                RequestedByDoctorName: doc?.FullName ?? doc?.User?.FullName,
                ClinicalIndication: preAuth.ClinicalIndication,
                MicrobiologyCultureResult: preAuth.MicrobiologyCultureResult,
                Status: preAuth.Status,
                ReviewedBySpecialistName: null,
                ReviewedAt: null,
                ReviewNotes: null,
                ApprovedDurationDays: preAuth.ApprovedDurationDays
            ));
        }

        public async Task<Result<AspPreAuthResponse>> ReviewAspPreAuthAsync(Guid preAuthId, ReviewAspPreAuthRequest request, string specialistUserId, CancellationToken cancellationToken = default)
        {
            var preAuth = await _context.AspDrugPreAuths
                .Include(a => a.Patient).ThenInclude(p => p!.User)
                .Include(a => a.RequestedByDoctor).ThenInclude(d => d!.User)
                .FirstOrDefaultAsync(a => a.Id == preAuthId, cancellationToken);

            if (preAuth == null)
            {
                return Result.Failure<AspPreAuthResponse>(QualityErrors.AspPreAuthNotFound);
            }

            if (preAuth.Status != AspRestrictionStatus.PendingApproval)
            {
                return Result.Failure<AspPreAuthResponse>(QualityErrors.InvalidAspStatus);
            }

            var specialist = await _context.Users.FindAsync([specialistUserId], cancellationToken);

            preAuth.Status = request.IsApproved ? AspRestrictionStatus.Approved : AspRestrictionStatus.Rejected;
            preAuth.ReviewedBySpecialistId = specialistUserId;
            preAuth.ReviewedAt = DateTime.UtcNow;
            preAuth.ReviewNotes = request.ReviewNotes.Trim();
            if (request.IsApproved && request.ApprovedDurationDays > 0)
            {
                preAuth.ApprovedDurationDays = request.ApprovedDurationDays;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new AspPreAuthResponse(
                Id: preAuth.Id,
                PatientId: preAuth.PatientId,
                PatientName: preAuth.Patient?.User?.FullName,
                PrescriptionId: preAuth.PrescriptionId,
                RestrictedDrugName: preAuth.RestrictedDrugName,
                RequestedByDoctorName: preAuth.RequestedByDoctor?.FullName ?? preAuth.RequestedByDoctor?.User?.FullName,
                ClinicalIndication: preAuth.ClinicalIndication,
                MicrobiologyCultureResult: preAuth.MicrobiologyCultureResult,
                Status: preAuth.Status,
                ReviewedBySpecialistName: specialist?.FullName,
                ReviewedAt: preAuth.ReviewedAt,
                ReviewNotes: preAuth.ReviewNotes,
                ApprovedDurationDays: preAuth.ApprovedDurationDays
            ));
        }

        public async Task<Result<IReadOnlyList<AspPreAuthResponse>>> GetAspPreAuthsAsync(CancellationToken cancellationToken = default)
        {
            var preAuths = await _context.AspDrugPreAuths
                .Include(a => a.Patient).ThenInclude(p => p!.User)
                .Include(a => a.RequestedByDoctor).ThenInclude(d => d!.User)
                .Include(a => a.ReviewedBySpecialist)
                .OrderByDescending(a => a.CreatedOn)
                .ToListAsync(cancellationToken);

            var responses = preAuths.Select(a => new AspPreAuthResponse(
                Id: a.Id,
                PatientId: a.PatientId,
                PatientName: a.Patient?.User?.FullName,
                PrescriptionId: a.PrescriptionId,
                RestrictedDrugName: a.RestrictedDrugName,
                RequestedByDoctorName: a.RequestedByDoctor?.FullName ?? a.RequestedByDoctor?.User?.FullName,
                ClinicalIndication: a.ClinicalIndication,
                MicrobiologyCultureResult: a.MicrobiologyCultureResult,
                Status: a.Status,
                ReviewedBySpecialistName: a.ReviewedBySpecialist?.FullName,
                ReviewedAt: a.ReviewedAt,
                ReviewNotes: a.ReviewNotes,
                ApprovedDurationDays: a.ApprovedDurationDays
            )).ToList();

            return Result.Success<IReadOnlyList<AspPreAuthResponse>>(responses);
        }

        #endregion

        #region Clinical Quality Audits & KPI Compliance

        public async Task<Result<QualityAuditResponse>> RecordQualityAuditAsync(CreateQualityAuditRequest request, string auditorUserId, CancellationToken cancellationToken = default)
        {
            var compliance = request.TotalObservationsCount > 0
                ? Math.Round(((decimal)request.CompliantObservationsCount / request.TotalObservationsCount) * 100m, 2)
                : 0m;

            var auditor = await _context.Users.FindAsync([auditorUserId], cancellationToken);

            var audit = new QualityAuditRecord
            {
                Id = Guid.CreateVersion7(),
                AuditType = request.AuditType,
                AuditDate = DateTime.UtcNow,
                DepartmentLocation = request.DepartmentLocation.Trim(),
                TotalObservationsCount = request.TotalObservationsCount,
                CompliantObservationsCount = request.CompliantObservationsCount,
                CompliancePercentage = compliance,
                AuditorStaffUserId = auditorUserId,
                FindingsAndRecommendations = request.FindingsAndRecommendations.Trim()
            };

            await _context.QualityAuditRecords.AddAsync(audit, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new QualityAuditResponse(
                Id: audit.Id,
                AuditType: audit.AuditType,
                AuditDate: audit.AuditDate,
                DepartmentLocation: audit.DepartmentLocation,
                TotalObservationsCount: audit.TotalObservationsCount,
                CompliantObservationsCount: audit.CompliantObservationsCount,
                CompliancePercentage: audit.CompliancePercentage,
                AuditorName: auditor?.FullName,
                FindingsAndRecommendations: audit.FindingsAndRecommendations
            ));
        }

        public async Task<Result<IReadOnlyList<QualityAuditResponse>>> GetQualityAuditsAsync(CancellationToken cancellationToken = default)
        {
            var audits = await _context.QualityAuditRecords
                .Include(a => a.AuditorStaffUser)
                .OrderByDescending(a => a.AuditDate)
                .ToListAsync(cancellationToken);

            var responses = audits.Select(a => new QualityAuditResponse(
                Id: a.Id,
                AuditType: a.AuditType,
                AuditDate: a.AuditDate,
                DepartmentLocation: a.DepartmentLocation,
                TotalObservationsCount: a.TotalObservationsCount,
                CompliantObservationsCount: a.CompliantObservationsCount,
                CompliancePercentage: a.CompliancePercentage,
                AuditorName: a.AuditorStaffUser?.FullName,
                FindingsAndRecommendations: a.FindingsAndRecommendations
            )).ToList();

            return Result.Success<IReadOnlyList<QualityAuditResponse>>(responses);
        }

        #endregion

        #region Helpers

        private static SafetyIncidentResponse MapIncidentToResponse(PatientSafetyIncident i)
        {
            var rcas = i.RootCauseAnalyses.Select(r => new IncidentRcaResponse(
                Id: r.Id,
                IncidentId: r.IncidentId,
                Methodology: r.Methodology,
                PrimaryRootCause: r.PrimaryRootCause,
                ContributingFactors: r.ContributingFactors,
                InvestigatorName: r.InvestigatedByStaffUser?.FullName,
                CompletedDate: r.CompletedDate
            )).ToList();

            var capas = i.CapaActions.Select(c => new IncidentCapaResponse(
                Id: c.Id,
                IncidentId: c.IncidentId,
                ActionDescription: c.ActionDescription,
                TargetCompletionDate: c.TargetCompletionDate,
                ResponsiblePersonName: c.ResponsiblePersonName,
                IsImplemented: c.IsImplemented,
                ImplementedDate: c.ImplementedDate,
                VerificationNotes: c.VerificationNotes
            )).ToList();

            return new SafetyIncidentResponse(
                Id: i.Id,
                IncidentNumber: i.IncidentNumber,
                IncidentDate: i.IncidentDate,
                Category: i.Category,
                Severity: i.Severity,
                Location: i.Location,
                PatientId: i.PatientId,
                PatientName: i.Patient?.User?.FullName,
                ReporterName: i.ReportedByStaffUser?.FullName,
                Description: i.Description,
                ImmediateActionTaken: i.ImmediateActionTaken,
                Status: i.Status,
                IsSentinelEvent: i.IsSentinelEvent,
                RootCauseAnalyses: rcas,
                CapaActions: capas
            );
        }

        #endregion
    }
}

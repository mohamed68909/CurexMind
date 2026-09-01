using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Quality;

namespace CurexMind.API.Services.Interface
{
    public interface IQualityAndSafetyService
    {
        // TASK-105: Patient Safety Incident & Sentinel Event Reporting
        Task<Result<SafetyIncidentResponse>> ReportIncidentAsync(ReportSafetyIncidentRequest request, string reporterUserId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<SafetyIncidentResponse>>> GetIncidentsAsync(CancellationToken cancellationToken = default);
        Task<Result<SafetyIncidentResponse>> GetIncidentByIdAsync(Guid incidentId, CancellationToken cancellationToken = default);

        // TASK-106: Root Cause Analysis (RCA) & CAPA Action Tracking
        Task<Result<IncidentRcaResponse>> AddRcaAsync(Guid incidentId, AddRcaRequest request, string investigatorUserId, CancellationToken cancellationToken = default);
        Task<Result<IncidentCapaResponse>> AddCapaActionAsync(Guid incidentId, AddCapaRequest request, CancellationToken cancellationToken = default);
        Task<Result<IncidentCapaResponse>> ImplementCapaActionAsync(Guid capaId, ImplementCapaRequest request, CancellationToken cancellationToken = default);

        // TASK-107: Healthcare-Associated Infection (HAI) Surveillance
        Task<Result<HaiRecordResponse>> CreateHaiRecordAsync(CreateHaiRecordRequest request, string nurseUserId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<HaiRecordResponse>>> GetHaiRecordsAsync(CancellationToken cancellationToken = default);

        // TASK-108: Antimicrobial Stewardship Program (ASP) & Restricted Drug Pre-Auth
        Task<Result<AspPreAuthResponse>> RequestAspPreAuthAsync(RequestAspPreAuthRequest request, CancellationToken cancellationToken = default);
        Task<Result<AspPreAuthResponse>> ReviewAspPreAuthAsync(Guid preAuthId, ReviewAspPreAuthRequest request, string specialistUserId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<AspPreAuthResponse>>> GetAspPreAuthsAsync(CancellationToken cancellationToken = default);

        // TASK-109 & TASK-110: Clinical Quality Audits & KPI Compliance Scoring
        Task<Result<QualityAuditResponse>> RecordQualityAuditAsync(CreateQualityAuditRequest request, string auditorUserId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<QualityAuditResponse>>> GetQualityAuditsAsync(CancellationToken cancellationToken = default);
    }
}

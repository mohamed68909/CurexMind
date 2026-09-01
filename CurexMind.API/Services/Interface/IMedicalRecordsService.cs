using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.MedicalRecords;

namespace CurexMind.API.Services.Interface
{
    public interface IMedicalRecordsService
    {
        // TASK-035: Unified Central EHR
        Task<Result<UnifiedEhrResponse>> GetUnifiedEhrAsync(Guid patientId, string accessedByUserId, string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default);

        // TASK-037: ICD-10 Diagnosis History
        Task<Result<IReadOnlyList<Icd10DiagnosisHistoryItem>>> GetIcd10DiagnosisHistoryAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-038: Vital Signs Time-Series & Trends Analysis
        Task<Result<VitalSignsAnalyticsResponse>> GetVitalSignsAnalyticsAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-039: Medical Records Export (JSON / HTML)
        Task<Result<MedicalRecordExportResponse>> ExportMedicalRecordAsync(Guid patientId, string accessedByUserId, string format = "JSON", string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default);

        // TASK-040: Access Audit Logging
        Task<Result<IReadOnlyList<MedicalRecordAuditLogResponse>>> GetAccessAuditLogsAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-041: Clinical Risk Alerts
        Task<Result<IReadOnlyList<PatientRiskAlertResponse>>> GetPatientRiskAlertsAsync(Guid patientId, bool activeOnly = true, CancellationToken cancellationToken = default);
        Task<Result<PatientRiskAlertResponse>> CreatePatientRiskAlertAsync(Guid patientId, string staffUserId, CreatePatientRiskAlertRequest request, CancellationToken cancellationToken = default);
        Task<Result<PatientRiskAlertResponse>> ResolvePatientRiskAlertAsync(Guid alertId, string staffUserId, ResolvePatientRiskAlertRequest request, CancellationToken cancellationToken = default);
    }
}

using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.MedicalRecords
{
    public record MedicalRecordExportResponse(
        Guid PatientId,
        string MedicalRecordNumber,
        string PatientName,
        string ExportFormat, // "JSON" or "HTML"
        DateTime GeneratedAt,
        string GeneratedBy,
        string Content
    );

    public record MedicalRecordAuditLogResponse(
        Guid Id,
        Guid PatientId,
        string AccessedByUserId,
        string AccessedByName,
        string Action,
        DateTime AccessedAt,
        string? IpAddress,
        string? UserAgent,
        string? AccessReason
    );

    public record CreatePatientRiskAlertRequest(
        RiskAlertType AlertType,
        RiskAlertSeverity Severity,
        string Description
    );

    public record ResolvePatientRiskAlertRequest(
        string ResolutionNotes
    );

    public record PatientRiskAlertResponse(
        Guid Id,
        Guid PatientId,
        RiskAlertType AlertType,
        RiskAlertSeverity Severity,
        string Description,
        bool IsActive,
        string? RecordedByStaffId,
        string? RecordedByName,
        DateTime RecordedAt,
        DateTime? ResolvedAt,
        string? ResolvedByName,
        string? ResolutionNotes
    );
}

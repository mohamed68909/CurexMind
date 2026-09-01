using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Quality
{
    public record RequestAspPreAuthRequest(
        Guid PatientId,
        Guid? PrescriptionId,
        string RestrictedDrugName,
        Guid? RequestedByDoctorId,
        string ClinicalIndication,
        string? MicrobiologyCultureResult,
        int RequestedDurationDays
    );

    public record ReviewAspPreAuthRequest(
        bool IsApproved,
        int ApprovedDurationDays,
        string ReviewNotes
    );

    public record AspPreAuthResponse(
        Guid Id,
        Guid PatientId,
        string? PatientName,
        Guid? PrescriptionId,
        string RestrictedDrugName,
        string? RequestedByDoctorName,
        string ClinicalIndication,
        string? MicrobiologyCultureResult,
        AspRestrictionStatus Status,
        string? ReviewedBySpecialistName,
        DateTime? ReviewedAt,
        string? ReviewNotes,
        int ApprovedDurationDays
    );

    public record CreateQualityAuditRequest(
        QualityAuditType AuditType,
        string DepartmentLocation,
        int TotalObservationsCount,
        int CompliantObservationsCount,
        string FindingsAndRecommendations
    );

    public record QualityAuditResponse(
        Guid Id,
        QualityAuditType AuditType,
        DateTime AuditDate,
        string DepartmentLocation,
        int TotalObservationsCount,
        int CompliantObservationsCount,
        decimal CompliancePercentage,
        string? AuditorName,
        string FindingsAndRecommendations
    );
}

using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.EMPI
{
    public record PotentialDuplicateResponse(
        Guid Id,
        Guid PrimaryPatientId,
        string PrimaryPatientName,
        string PrimaryPatientMrn,
        string? PrimaryPatientNationalId,
        string? PrimaryPatientPhone,
        Guid CandidatePatientId,
        string CandidatePatientName,
        string CandidatePatientMrn,
        string? CandidatePatientNationalId,
        string? CandidatePatientPhone,
        decimal MatchScore,
        string MatchReasons,
        DuplicateMatchConfidence Status
    );

    public record MergePatientRequest(
        Guid SourcePatientId,
        Guid TargetPatientId,
        string ClinicalReason
    );

    public record MergePatientResponse(
        Guid MergeAuditId,
        Guid SourcePatientId,
        Guid TargetPatientId,
        string TargetPatientName,
        string TargetPatientMrn,
        DateTime MergedAt,
        string MergedEntitiesSummary
    );

    public record GrantProxyAccessRequest(
        Guid PatientId,
        string ProxyUserId,
        ProxyRelationshipType Relationship,
        bool HasAccessToRecords,
        bool HasAccessToAppointments,
        bool HasAccessToBilling,
        DateTime? ExpiresAt
    );

    public record ProxyAccessResponse(
        Guid Id,
        Guid PatientId,
        string? PatientName,
        string ProxyUserId,
        string? ProxyUserName,
        ProxyRelationshipType Relationship,
        bool HasAccessToRecords,
        bool HasAccessToAppointments,
        bool HasAccessToBilling,
        ProxyAccessStatus Status,
        DateTime GrantedAt,
        DateTime? ExpiresAt
    );

    public record SendPortalMessageRequest(
        Guid PatientId,
        Guid DoctorId,
        PortalMessageSenderType SenderType,
        string Subject,
        string MessageBody
    );

    public record PortalMessageResponse(
        Guid Id,
        Guid PatientId,
        string? PatientName,
        Guid DoctorId,
        string? DoctorName,
        PortalMessageSenderType SenderType,
        string SenderUserId,
        string? SenderName,
        string Subject,
        string MessageBody,
        DateTime SentAt,
        bool IsRead,
        DateTime? ReadAt
    );
}

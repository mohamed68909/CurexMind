using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.ClinicalTrials
{
    public record CreateProtocolRequest(
        string Title,
        TrialPhase Phase,
        Guid PrincipalInvestigatorDoctorId,
        int TargetEnrollment,
        DateTime StartDate,
        DateTime? EndDate,
        string EligibilityCriteriaJson
    );

    public record ProtocolResponse(
        Guid Id,
        string ProtocolCode,
        string Title,
        TrialPhase Phase,
        Guid PrincipalInvestigatorDoctorId,
        string? PrincipalInvestigatorName,
        TrialStatus Status,
        int TargetEnrollment,
        DateTime StartDate,
        DateTime? EndDate,
        string EligibilityCriteriaJson,
        IReadOnlyList<StudyArmResponse> StudyArms
    );

    public record AddStudyArmRequest(
        string ArmName,
        string Description,
        string TreatmentIntervention
    );

    public record StudyArmResponse(
        Guid Id,
        Guid TrialProtocolId,
        string ArmName,
        string Description,
        string TreatmentIntervention
    );

    public record EnrollSubjectRequest(
        Guid TrialProtocolId,
        Guid PatientId,
        bool ConsentObtained
    );

    public record SubjectEnrollmentResponse(
        Guid Id,
        Guid TrialProtocolId,
        string ProtocolCode,
        Guid PatientId,
        string? PatientName,
        string? PatientMrn,
        string SubjectCode,
        Guid? StudyArmId,
        string? StudyArmName,
        SubjectEnrollmentStatus Status,
        bool ConsentObtained,
        DateTime? ConsentTimestamp,
        DateTime EnrolledAt
    );

    public record ReportAdverseEventRequest(
        Guid TrialProtocolId,
        Guid TrialSubjectId,
        string EventDescription,
        AdverseEventSeverity Severity,
        AdverseEventCausality Causality,
        bool IsSeriousAdverseEvent
    );

    public record AdverseEventResponse(
        Guid Id,
        Guid TrialProtocolId,
        string ProtocolCode,
        Guid TrialSubjectId,
        string SubjectCode,
        string ReportedByStaffUserId,
        string? ReportedByStaffName,
        string EventDescription,
        AdverseEventSeverity Severity,
        AdverseEventCausality Causality,
        bool IsSeriousAdverseEvent,
        bool SaeExpeditedReported,
        DateTime ReportedAt
    );

    public record RegisterBioSpecimenRequest(
        Guid PatientId,
        Guid? TrialSubjectId,
        BioSpecimenType SpecimenType,
        decimal VolumeMl,
        string FreezerIdentifier,
        string RackNumber,
        string BoxNumber,
        string GridCoordinate,
        decimal StorageTemperatureCelsius
    );

    public record BioSpecimenResponse(
        Guid Id,
        string SpecimenBarcode,
        Guid PatientId,
        string? PatientName,
        string? PatientMrn,
        Guid? TrialSubjectId,
        string? SubjectCode,
        BioSpecimenType SpecimenType,
        decimal VolumeMl,
        string FreezerIdentifier,
        string RackNumber,
        string BoxNumber,
        string GridCoordinate,
        decimal StorageTemperatureCelsius,
        BioSpecimenStatus Status,
        DateTime CollectedAt,
        string? CheckedOutByUserName,
        DateTime? CheckedOutAt,
        string? CheckoutReason
    );

    public record CheckoutBioSpecimenRequest(
        string CheckoutReason
    );
}

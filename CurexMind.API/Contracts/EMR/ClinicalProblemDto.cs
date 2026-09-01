using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.EMR
{
    public record CreateClinicalProblemRequest(
        string Icd10Code,
        string Description,
        ProblemStatus Status,
        Guid? DiagnosingDoctorId,
        DateTime DiagnosedDate,
        string? ClinicalNotes
    );

    public record ClinicalProblemResponse(
        Guid Id,
        Guid PatientId,
        string Icd10Code,
        string Description,
        ProblemStatus Status,
        DateTime DiagnosedDate,
        DateTime? ResolvedDate,
        string? DiagnosingDoctorName,
        string? ClinicalNotes
    );

    public record ResolveClinicalProblemRequest(
        string? ClinicalNotes
    );

    public record CreateChronicCarePlanRequest(
        ChronicCareCondition Condition,
        Guid? PrimaryDoctorId,
        string TargetBiometricGoals,
        int ReviewFrequencyMonths,
        string? ActionPlanNotes
    );

    public record ChronicCarePlanResponse(
        Guid Id,
        Guid PatientId,
        ChronicCareCondition Condition,
        string? PrimaryDoctorName,
        string TargetBiometricGoals,
        int ReviewFrequencyMonths,
        DateTime CreatedDate,
        DateTime NextReviewDate,
        bool IsActive,
        string? ActionPlanNotes
    );

    public record CreateSbarHandoverRequest(
        string? ReceivingStaffUserId,
        string Situation,
        string Background,
        string Assessment,
        string Recommendation
    );

    public record ClinicalHandoverSbarResponse(
        Guid Id,
        Guid PatientId,
        string? ReportingStaffName,
        string? ReceivingStaffName,
        DateTime HandoverTime,
        string Situation,
        string Background,
        string Assessment,
        string Recommendation
    );

    public record LongitudinalRecordPrintResponse(
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        string Gender,
        int Age,
        string BloodGroup,
        IReadOnlyList<ClinicalProblemResponse> ActiveProblems,
        IReadOnlyList<ClinicalProblemResponse> ResolvedProblems,
        IReadOnlyList<ChronicCarePlanResponse> CarePlans,
        IReadOnlyList<TimelineEventItemResponse> TimelineEvents,
        string PrintableHtmlDossier
    );
}

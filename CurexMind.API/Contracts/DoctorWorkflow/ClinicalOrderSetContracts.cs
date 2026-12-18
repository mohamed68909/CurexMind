using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.DoctorWorkflow
{
    public record CreateClinicalOrderSetRequest(
        string Title,
        string Specialty,
        string? Description,
        string? DiagnosisIcd10Code,
        string? DiagnosisName,
        Guid? CreatedByDoctorId,
        bool IsGlobalTemplate,
        IReadOnlyList<CreateClinicalOrderSetItemRequest> Items
    );

    public record CreateClinicalOrderSetItemRequest(
        string MedicationName,
        MedicationForm Form,
        string Strength,
        string Frequency,
        MedicationRoute Route,
        int DurationDays,
        int Quantity,
        string? InstructionsArabic,
        string? InstructionsEnglish,
        string? ClinicalNotes
    );

    public record ClinicalOrderSetResponse(
        Guid Id,
        string Title,
        string Specialty,
        string? Description,
        string? DiagnosisIcd10Code,
        string? DiagnosisName,
        Guid? CreatedByDoctorId,
        string? CreatedByDoctorName,
        bool IsGlobalTemplate,
        bool IsActive,
        IReadOnlyList<ClinicalOrderSetItemResponse> Items
    );

    public record ClinicalOrderSetItemResponse(
        Guid Id,
        string MedicationName,
        MedicationForm Form,
        string Strength,
        string Frequency,
        MedicationRoute Route,
        int DurationDays,
        int Quantity,
        string? InstructionsArabic,
        string? InstructionsEnglish,
        string? ClinicalNotes
    );

    public record ApplyOrderSetResponse(
        Guid EncounterId,
        Guid OrderSetId,
        string OrderSetTitle,
        Guid GeneratedPrescriptionId,
        string PrescriptionNumber,
        int ItemsCount,
        DateTime AppliedAt
    );
}

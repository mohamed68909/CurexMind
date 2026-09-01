using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.DoctorWorkflow
{
    public record PrescriptionItemRequest(
        string MedicationName,
        MedicationForm Form,
        string Strength,
        string Frequency,
        MedicationRoute Route = MedicationRoute.Oral,
        int DurationDays = 7,
        int Quantity = 1,
        string? Instructions = null
    );

    public record CreatePrescriptionRequest(
        Guid PatientId,
        Guid DoctorId,
        Guid? EncounterId = null,
        string? Notes = null,
        IReadOnlyList<PrescriptionItemRequest> Items = null!
    );

    public record PrescriptionItemResponse(
        Guid Id,
        string MedicationName,
        MedicationForm Form,
        string Strength,
        string Frequency,
        MedicationRoute Route,
        int DurationDays,
        int Quantity,
        string? Instructions,
        string? AllergyWarning
    );

    public record PrescriptionResponse(
        Guid Id,
        string PrescriptionNumber,
        Guid PatientId,
        string? PatientName,
        Guid DoctorId,
        string? DoctorName,
        Guid? EncounterId,
        DateTime IssueDate,
        string? Notes,
        bool IsCancelled,
        IReadOnlyList<PrescriptionItemResponse> Items
    );
}

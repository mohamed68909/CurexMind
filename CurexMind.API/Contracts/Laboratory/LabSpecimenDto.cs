using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Laboratory
{
    public record CollectSpecimenRequest(
        Guid PatientId,
        Guid? DiagnosticOrderId,
        SpecimenType SpecimenType,
        string CollectionTube,
        string? Notes = null
    );

    public record RejectSpecimenRequest(
        SpecimenRejectionReason RejectionReason,
        string RejectionNotes
    );

    public record LabSpecimenResponse(
        Guid Id,
        string AccessionNumber,
        string BarcodeString,
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        Guid? DiagnosticOrderId,
        SpecimenType SpecimenType,
        string CollectionTube,
        DateTime? CollectedAt,
        string? CollectedByName,
        DateTime? ReceivedAt,
        string? ReceivedByName,
        SpecimenStatus Status,
        SpecimenRejectionReason RejectionReason,
        string? RejectionNotes,
        string PrintableBarcodeSlip
    );

    public record LabWorklistFilterRequest(
        SpecimenStatus? Status = null,
        SpecimenType? SpecimenType = null,
        DateTime? Date = null
    );
}

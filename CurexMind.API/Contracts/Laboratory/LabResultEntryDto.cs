using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Laboratory
{
    public record EnterLabParameterResultRequest(
        Guid? DiagnosticOrderItemId,
        string ParameterCode,
        string ParameterName,
        decimal? NumericValue,
        string? TextValue,
        string Unit,
        decimal? ReferenceRangeLow,
        decimal? ReferenceRangeHigh,
        decimal? CriticalLow,
        decimal? CriticalHigh
    );

    public record BatchEnterLabResultsRequest(
        IReadOnlyList<EnterLabParameterResultRequest> Parameters
    );

    public record LabTestParameterResultResponse(
        Guid Id,
        Guid LabSpecimenId,
        Guid? DiagnosticOrderItemId,
        string ParameterCode,
        string ParameterName,
        decimal? NumericValue,
        string? TextValue,
        string Unit,
        decimal? ReferenceRangeLow,
        decimal? ReferenceRangeHigh,
        decimal? CriticalLow,
        decimal? CriticalHigh,
        ResultFlag Flag,
        decimal? PreviousValue,
        DateTime? PreviousResultDate,
        double? DeltaChangePercent,
        bool IsDeltaFlagged,
        string? PerformedByTechName,
        DateTime PerformedAt
    );

    public record VerifyLabReportRequest(
        string? PathologistComments
    );

    public record AcknowledgePanicAlertRequest(
        string AcknowledgeNotes
    );

    public record LabVerificationResponse(
        Guid Id,
        Guid LabSpecimenId,
        string? VerifiedByDoctorName,
        DateTime? VerifiedAt,
        string? PathologistComments,
        bool IsVerified,
        bool HasPanicValues,
        bool IsPanicAlertNotified,
        string? PanicAcknowledgedByDoctorName,
        DateTime? PanicAcknowledgedAt,
        string? PanicAcknowledgeNotes
    );

    public record LabReportPrintResponse(
        Guid SpecimenId,
        string AccessionNumber,
        string PatientName,
        string MedicalRecordNumber,
        string Gender,
        int Age,
        SpecimenType SpecimenType,
        DateTime? CollectedAt,
        DateTime? ReceivedAt,
        DateTime? VerifiedAt,
        string? VerifiedByDoctorName,
        bool HasPanicValues,
        IReadOnlyList<LabTestParameterResultResponse> Results,
        string? PathologistComments,
        string PrintableHtmlReport
    );
}

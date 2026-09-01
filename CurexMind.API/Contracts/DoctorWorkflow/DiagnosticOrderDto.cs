using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.DoctorWorkflow
{
    public record DiagnosticOrderItemRequest(
        string TestCode,
        string TestName,
        string? Notes = null
    );

    public record CreateDiagnosticOrderRequest(
        Guid PatientId,
        Guid DoctorId,
        Guid? EncounterId = null,
        DiagnosticOrderType OrderType = DiagnosticOrderType.Laboratory,
        DiagnosticOrderPriority Priority = DiagnosticOrderPriority.Routine,
        string ClinicalIndication = "",
        string? Notes = null,
        IReadOnlyList<DiagnosticOrderItemRequest> Items = null!
    );

    public record UpdateDiagnosticOrderItemRequest(
        DiagnosticOrderStatus Status,
        string? ResultSummary = null,
        string? Notes = null
    );

    public record DiagnosticOrderItemResponse(
        Guid Id,
        string TestCode,
        string TestName,
        DiagnosticOrderStatus Status,
        string? ResultSummary,
        string? Notes
    );

    public record DiagnosticOrderResponse(
        Guid Id,
        string OrderNumber,
        Guid PatientId,
        string? PatientName,
        Guid DoctorId,
        string? DoctorName,
        Guid? EncounterId,
        DiagnosticOrderType OrderType,
        DiagnosticOrderPriority Priority,
        DiagnosticOrderStatus Status,
        string ClinicalIndication,
        DateTime OrderedDate,
        string? Notes,
        IReadOnlyList<DiagnosticOrderItemResponse> Items
    );
}

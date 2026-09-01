using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.ReceptionistWorkflow
{
    public record CollectFrontDeskFeeRequest(
        Guid InvoiceId,
        decimal Amount,
        PaymentMethod PaymentMethod,
        string? TransactionReference = null,
        string? Notes = null
    );

    public record FrontDeskReceiptResponse(
        Guid PaymentId,
        Guid InvoiceId,
        string InvoiceNumber,
        string PatientName,
        string MedicalRecordNumber,
        decimal AmountPaid,
        PaymentMethod PaymentMethod,
        decimal RemainingBalance,
        DateTime PaidAt,
        string CashierName,
        string PrintableReceipt
    );

    public record OpenCashDrawerShiftRequest(
        decimal OpeningBalance,
        string? Notes = null
    );

    public record CloseCashDrawerShiftRequest(
        decimal ActualClosingCash,
        string? Notes = null
    );

    public record CashDrawerShiftResponse(
        Guid Id,
        string ReceptionistUserId,
        string ReceptionistName,
        DateTime OpenedAt,
        DateTime? ClosedAt,
        decimal OpeningBalance,
        decimal TotalCashCollected,
        decimal TotalCardCollected,
        decimal TotalRefunds,
        decimal ExpectedClosingCash,
        decimal? ActualClosingCash,
        decimal? VarianceAmount,
        ShiftStatus Status,
        string? Notes
    );
}

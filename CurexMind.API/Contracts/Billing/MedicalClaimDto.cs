using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Billing
{
    public record CreateMedicalClaimItemRequest(
        ChargeCategory Category,
        string ServiceCode,
        string Description,
        int Quantity,
        decimal UnitPriceEGP
    );

    public record GenerateMedicalClaimRequest(
        Guid PatientId,
        Guid PatientInsurancePolicyId,
        Guid? EncounterId,
        Guid? EmergencyVisitId,
        string PrimaryIcd10Code,
        string PrimaryDiagnosis,
        string? SecondaryIcd10Code,
        IReadOnlyList<CreateMedicalClaimItemRequest> Items
    );

    public record MedicalClaimItemResponse(
        Guid Id,
        ChargeCategory Category,
        string ServiceCode,
        string Description,
        int Quantity,
        decimal UnitPriceEGP,
        decimal TotalAmountEGP,
        decimal ApprovedAmountEGP,
        bool IsCovered
    );

    public record MedicalClaimResponse(
        Guid Id,
        string ClaimNumber,
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        Guid PatientInsurancePolicyId,
        string InsuranceCompanyName,
        string PolicyNumber,
        string MemberId,
        Guid? EncounterId,
        Guid? EmergencyVisitId,
        string PrimaryIcd10Code,
        string PrimaryDiagnosis,
        string? SecondaryIcd10Code,
        ClaimStatus Status,
        decimal TotalClaimAmountEGP,
        decimal ApprovedAmountEGP,
        decimal PatientShareEGP,
        decimal InsuranceShareEGP,
        string? DenialReasonCode,
        string? DenialNotes,
        string? AppealNotes,
        DateTime SubmittedAt,
        DateTime? AdjudicatedAt,
        IReadOnlyList<MedicalClaimItemResponse> Items
    );

    public record AdjudicateClaimRequest(
        bool IsApproved,
        decimal? ApprovedAmountEGP,
        string? DenialReasonCode,
        string? DenialNotes
    );

    public record AppealClaimRequest(
        string AppealNotes
    );

    public record CollectInvoicePaymentRequest(
        decimal AmountPaidEGP,
        PaymentTenderType PaymentMethod,
        string? TransactionReference,
        string? ReceiptNotes
    );

    public record PatientReceiptResponse(
        Guid Id,
        string ReceiptNumber,
        Guid InvoiceId,
        Guid PatientId,
        string PatientName,
        decimal AmountPaidEGP,
        PaymentTenderType PaymentMethod,
        string? TransactionReference,
        string? CollectedByName,
        DateTime PaidAt,
        string? ReceiptNotes
    );

    public record TaxInvoicePrintResponse(
        Guid InvoiceId,
        string InvoiceNumber,
        string PatientName,
        string MedicalRecordNumber,
        string ClinicName,
        string ClinicTaxNumber,
        DateTime InvoiceDate,
        decimal TotalAmountEGP,
        decimal DiscountAmountEGP,
        decimal TaxAmountEGP,
        decimal InsuranceShareEGP,
        decimal PatientShareEGP,
        decimal AmountPaidEGP,
        decimal RemainingBalanceEGP,
        IReadOnlyList<BillingChargeResponse> ItemizedCharges,
        IReadOnlyList<PatientReceiptResponse> Receipts,
        string QrCodeBase64,
        string PrintableHtmlInvoice
    );
}

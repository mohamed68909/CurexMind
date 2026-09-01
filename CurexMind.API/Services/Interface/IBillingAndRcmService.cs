using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Billing;

namespace CurexMind.API.Services.Interface
{
    public interface IBillingAndRcmService
    {
        // TASK-085: Multi-Payer Insurance & Patient Policy Enrollment
        Task<Result<InsuranceCompanyResponse>> CreateInsuranceCompanyAsync(CreateInsuranceCompanyRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<InsuranceCompanyResponse>>> GetInsuranceCompaniesAsync(CancellationToken cancellationToken = default);
        Task<Result<InsurancePlanResponse>> CreateInsurancePlanAsync(CreateInsurancePlanRequest request, CancellationToken cancellationToken = default);
        Task<Result<PatientInsurancePolicyResponse>> EnrollPatientPolicyAsync(Guid patientId, EnrollPatientPolicyRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<PatientInsurancePolicyResponse>>> GetPatientPoliciesAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-084: Service Charge Capture & Aggregation
        Task<Result<BillingChargeResponse>> CaptureChargeAsync(CreateBillingChargeRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<BillingChargeResponse>>> GetUnbilledChargesForPatientAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-086 & TASK-087: Medical Claim Generation & Automated Adjudication Splitter
        Task<Result<MedicalClaimResponse>> GenerateClaimAsync(GenerateMedicalClaimRequest request, CancellationToken cancellationToken = default);
        Task<Result<MedicalClaimResponse>> GetClaimByIdAsync(Guid claimId, CancellationToken cancellationToken = default);
        Task<Result<MedicalClaimResponse>> AdjudicateClaimAsync(Guid claimId, AdjudicateClaimRequest request, CancellationToken cancellationToken = default);

        // TASK-088: Claim Denial Management & Clinical Appeals
        Task<Result<MedicalClaimResponse>> AppealClaimAsync(Guid claimId, AppealClaimRequest request, CancellationToken cancellationToken = default);

        // TASK-089: Multi-Tender POS Payment Processing
        Task<Result<PatientReceiptResponse>> CollectInvoicePaymentAsync(Guid invoiceId, string collectorUserId, CollectInvoicePaymentRequest request, CancellationToken cancellationToken = default);

        // TASK-090: Standardized Printable Bilingual Tax Invoice with QR Code
        Task<Result<TaxInvoicePrintResponse>> GenerateTaxInvoicePrintAsync(Guid invoiceId, CancellationToken cancellationToken = default);
    }
}

using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Billing
{
    public record CreateInsuranceCompanyRequest(
        string CompanyName,
        string PayerCode,
        string ContactEmail,
        string ContactPhone,
        string? TaxNumber
    );

    public record InsuranceCompanyResponse(
        Guid Id,
        string CompanyName,
        string PayerCode,
        string ContactEmail,
        string ContactPhone,
        string? TaxNumber,
        bool IsActive,
        IReadOnlyList<InsurancePlanResponse> Plans
    );

    public record CreateInsurancePlanRequest(
        Guid InsuranceCompanyId,
        string PlanName,
        string NetworkTier,
        decimal CoveragePercentage,
        decimal FixedCoPayEGP,
        decimal AnnualDeductibleEGP,
        decimal MaxAnnualBenefitEGP,
        bool RequiresPriorAuthForSurgery = true,
        bool RequiresPriorAuthForRadiology = false
    );

    public record InsurancePlanResponse(
        Guid Id,
        Guid InsuranceCompanyId,
        string PlanName,
        string NetworkTier,
        decimal CoveragePercentage,
        decimal FixedCoPayEGP,
        decimal AnnualDeductibleEGP,
        decimal MaxAnnualBenefitEGP,
        bool RequiresPriorAuthForSurgery,
        bool RequiresPriorAuthForRadiology,
        bool IsActive
    );

    public record EnrollPatientPolicyRequest(
        Guid InsurancePlanId,
        string PolicyNumber,
        string MemberId,
        DateTime StartDate,
        DateTime EndDate
    );

    public record PatientInsurancePolicyResponse(
        Guid Id,
        Guid PatientId,
        Guid InsurancePlanId,
        string InsuranceCompanyName,
        string PlanName,
        string PolicyNumber,
        string MemberId,
        DateTime StartDate,
        DateTime EndDate,
        decimal CoveragePercentage,
        decimal FixedCoPayEGP,
        decimal AccumulatedDeductiblePaidEGP,
        bool IsActive
    );

    public record CreateBillingChargeRequest(
        Guid PatientId,
        Guid? EncounterId,
        Guid? EmergencyVisitId,
        Guid? StayId,
        Guid? SurgeryBookingId,
        ChargeCategory Category,
        string ServiceCode,
        string Description,
        int Quantity,
        decimal UnitPriceEGP
    );

    public record BillingChargeResponse(
        Guid Id,
        Guid PatientId,
        Guid? EncounterId,
        Guid? EmergencyVisitId,
        Guid? StayId,
        Guid? SurgeryBookingId,
        ChargeCategory Category,
        string ServiceCode,
        string Description,
        int Quantity,
        decimal UnitPriceEGP,
        decimal TotalAmountEGP,
        DateTime ChargedAt,
        bool IsBilled,
        Guid? InvoiceId
    );
}

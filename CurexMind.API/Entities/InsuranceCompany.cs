using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class InsuranceCompany : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public string CompanyName { get; set; } = string.Empty; // e.g. "Bupa Global", "AXA Egypt", "MetLife"
        public string PayerCode { get; set; } = string.Empty; // e.g. "PAYER-BUPA-01"
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string? TaxNumber { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<InsurancePlan> Plans { get; set; } = new List<InsurancePlan>();
    }

    public class InsurancePlan : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid InsuranceCompanyId { get; set; }
        public InsuranceCompany? InsuranceCompany { get; set; }

        public string PlanName { get; set; } = string.Empty; // e.g. "Gold Network Care"
        public string NetworkTier { get; set; } = "Tier 1"; // Tier 1, Tier 2, Tier 3

        public decimal CoveragePercentage { get; set; } = 80.0m; // e.g. 80.0%
        public decimal FixedCoPayEGP { get; set; } = 50.0m; // e.g. 50 EGP per consultation
        public decimal AnnualDeductibleEGP { get; set; } = 500.0m;
        public decimal MaxAnnualBenefitEGP { get; set; } = 100000.0m;

        public bool RequiresPriorAuthForSurgery { get; set; } = true;
        public bool RequiresPriorAuthForRadiology { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public ICollection<PatientInsurancePolicy> Policies { get; set; } = new List<PatientInsurancePolicy>();
    }

    public class PatientInsurancePolicy : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid InsurancePlanId { get; set; }
        public InsurancePlan? InsurancePlan { get; set; }

        public string PolicyNumber { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;

        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddYears(1);

        public decimal AccumulatedDeductiblePaidEGP { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

using CurexMind.API.Contracts.Billing;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class MedicalClaimAdjudicationAndSplitIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public MedicalClaimAdjudicationAndSplitIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Accountant_CanGenerateClaim_AndAdjudicateWithMathematicalSplit()
        {
            // Arrange
            var acctClient = _factory.CreateAccountantClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Setup Insurance Company & Plan (80% coverage with 50 EGP co-pay)
            var compReq = new CreateInsuranceCompanyRequest("AXA Egypt", $"PAYER-AXA-{Guid.NewGuid().ToString()[..6]}", "claims@axa.eg", "19777", "EG-TAX-112233");
            var compRes = await acctClient.PostAsJsonAsync("/api/billing/insurance/companies", compReq);
            var comp = await compRes.Content.ReadFromJsonAsync<InsuranceCompanyResponse>();

            var planReq = new CreateInsurancePlanRequest(comp!.Id, "Silver Care", "Tier 2", 80.0m, 50.0m, 500m, 150000m);
            var planRes = await acctClient.PostAsJsonAsync("/api/billing/insurance/plans", planReq);
            var plan = await planRes.Content.ReadFromJsonAsync<InsurancePlanResponse>();

            var polReq = new EnrollPatientPolicyRequest(plan!.Id, "POL-AXA-8899", "MEM-AXA-1122", DateTime.UtcNow.AddMonths(-1), DateTime.UtcNow.AddMonths(11));
            var polRes = await acctClient.PostAsJsonAsync($"/api/billing/patients/{patientId}/policies", polReq);
            var policy = await polRes.Content.ReadFromJsonAsync<PatientInsurancePolicyResponse>();

            // 2. Generate Electronic Claim with ICD-10 Diagnosis (Total: 1000 EGP)
            var claimReq = new GenerateMedicalClaimRequest(
                PatientId: patientId,
                PatientInsurancePolicyId: policy!.Id,
                EncounterId: null,
                EmergencyVisitId: null,
                PrimaryIcd10Code: "I20.0",
                PrimaryDiagnosis: "Unstable Angina Pectoris",
                SecondaryIcd10Code: "I10",
                Items: new List<CreateMedicalClaimItemRequest>
                {
                    new(ChargeCategory.Consultation, "CONS-SPEC", "Cardiology Specialist Visit", 1, 400.0m),
                    new(ChargeCategory.Laboratory, "LAB-TROPONIN", "High-Sensitivity Troponin-I", 1, 600.0m)
                }
            );

            var claimRes = await acctClient.PostAsJsonAsync("/api/billing/claims/generate", claimReq);
            claimRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var claim = await claimRes.Content.ReadFromJsonAsync<MedicalClaimResponse>();
            claim.Should().NotBeNull();
            claim!.ClaimNumber.Should().StartWith("CLM-");
            claim.TotalClaimAmountEGP.Should().Be(1000.0m);
            claim.Status.Should().Be(ClaimStatus.Submitted);

            // 3. Adjudicate Claim: Approve Full 1000 EGP
            // Calculation:
            // Gross Insurance (80% of 1000) = 800 EGP
            // Net Insurance (800 - 50 fixed co-pay) = 750 EGP
            // Patient Share = 1000 - 750 = 250 EGP
            var adjReq = new AdjudicateClaimRequest(
                IsApproved: true,
                ApprovedAmountEGP: 1000.0m,
                DenialReasonCode: null,
                DenialNotes: null
            );

            var adjRes = await acctClient.PostAsJsonAsync($"/api/billing/claims/{claim.Id}/adjudicate", adjReq);
            adjRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var adjClaim = await adjRes.Content.ReadFromJsonAsync<MedicalClaimResponse>();
            adjClaim.Should().NotBeNull();
            adjClaim!.Status.Should().Be(ClaimStatus.Approved);
            adjClaim.ApprovedAmountEGP.Should().Be(1000.0m);
            adjClaim.InsuranceShareEGP.Should().Be(750.0m);
            adjClaim.PatientShareEGP.Should().Be(250.0m);
        }
    }
}

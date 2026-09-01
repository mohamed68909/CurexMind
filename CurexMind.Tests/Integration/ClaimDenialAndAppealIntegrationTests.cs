using CurexMind.API.Contracts.Billing;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ClaimDenialAndAppealIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ClaimDenialAndAppealIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ClaimDenial_CanBeDocumented_AndAppealedByAccountant()
        {
            // Arrange
            var acctClient = _factory.CreateAccountantClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Setup Insurance Company & Plan
            var compReq = new CreateInsuranceCompanyRequest("MetLife Egypt", $"PAYER-MET-{Guid.NewGuid().ToString()[..6]}", "claims@metlife.eg", "19999", "EG-TAX-556677");
            var compRes = await acctClient.PostAsJsonAsync("/api/billing/insurance/companies", compReq);
            var comp = await compRes.Content.ReadFromJsonAsync<InsuranceCompanyResponse>();

            var planReq = new CreateInsurancePlanRequest(comp!.Id, "Bronze Network", "Tier 3", 70.0m, 100.0m, 1000m, 50000m);
            var planRes = await acctClient.PostAsJsonAsync("/api/billing/insurance/plans", planReq);
            var plan = await planRes.Content.ReadFromJsonAsync<InsurancePlanResponse>();

            var polReq = new EnrollPatientPolicyRequest(plan!.Id, "POL-MET-111", "MEM-MET-222", DateTime.UtcNow.AddMonths(-1), DateTime.UtcNow.AddMonths(11));
            var polRes = await acctClient.PostAsJsonAsync($"/api/billing/patients/{patientId}/policies", polReq);
            var policy = await polRes.Content.ReadFromJsonAsync<PatientInsurancePolicyResponse>();

            // 2. Generate Claim
            var claimReq = new GenerateMedicalClaimRequest(
                PatientId: patientId,
                PatientInsurancePolicyId: policy!.Id,
                EncounterId: null,
                EmergencyVisitId: null,
                PrimaryIcd10Code: "M54.5",
                PrimaryDiagnosis: "Low back pain with lumbar radiculopathy",
                SecondaryIcd10Code: null,
                Items: new List<CreateMedicalClaimItemRequest>
                {
                    new(ChargeCategory.Radiology, "RAD-MRI-LUMBAR", "MRI Lumbar Spine without Contrast", 1, 1800.0m)
                }
            );

            var claimRes = await acctClient.PostAsJsonAsync("/api/billing/claims/generate", claimReq);
            var claim = await claimRes.Content.ReadFromJsonAsync<MedicalClaimResponse>();

            // 3. Adjudicate Claim as Denied / Rejected
            var denialReq = new AdjudicateClaimRequest(
                IsApproved: false,
                ApprovedAmountEGP: 0m,
                DenialReasonCode: "DEN-04: Prior Authorization Required",
                DenialNotes: "MRI of spine requires clinical prior authorization letter prior to imaging acquisition."
            );

            var denRes = await acctClient.PostAsJsonAsync($"/api/billing/claims/{claim!.Id}/adjudicate", denialReq);
            denRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var denClaim = await denRes.Content.ReadFromJsonAsync<MedicalClaimResponse>();
            denClaim.Should().NotBeNull();
            denClaim!.Status.Should().Be(ClaimStatus.Rejected);
            denClaim.DenialReasonCode.Should().Contain("Prior Authorization Required");
            denClaim.PatientShareEGP.Should().Be(1800.0m);
            denClaim.InsuranceShareEGP.Should().Be(0m);

            // 4. Submit Clinical Appeal
            var appealReq = new AppealClaimRequest(
                AppealNotes: "Patient presented with acute cauda equina syndrome red flags (saddle anesthesia & bilateral motor deficit), mandating emergency MRI without waiting for standard 48h prior auth turnaround. Clinical justification letter attached."
            );

            var appealRes = await acctClient.PostAsJsonAsync($"/api/billing/claims/{claim.Id}/appeal", appealReq);
            appealRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var appealedClaim = await appealRes.Content.ReadFromJsonAsync<MedicalClaimResponse>();
            appealedClaim.Should().NotBeNull();
            appealedClaim!.Status.Should().Be(ClaimStatus.Appealed);
            appealedClaim.AppealNotes.Should().Contain("cauda equina syndrome red flags");
        }
    }
}

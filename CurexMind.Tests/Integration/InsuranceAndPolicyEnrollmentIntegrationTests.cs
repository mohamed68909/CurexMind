using CurexMind.API.Contracts.Billing;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class InsuranceAndPolicyEnrollmentIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public InsuranceAndPolicyEnrollmentIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Accountant_CanCreateInsuranceCompany_Plan_AndEnrollPatient()
        {
            // Arrange
            var acctClient = _factory.CreateAccountantClient();

            // 1. Create Insurance Company (Bupa Egypt)
            var compReq = new CreateInsuranceCompanyRequest(
                CompanyName: "Bupa Egypt Insurance",
                PayerCode: $"PAYER-BUPA-{Guid.NewGuid().ToString()[..6]}",
                ContactEmail: "claims@bupa.com.eg",
                ContactPhone: "19001",
                TaxNumber: "EG-TAX-998877"
            );

            var compRes = await acctClient.PostAsJsonAsync("/api/billing/insurance/companies", compReq);
            compRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var comp = await compRes.Content.ReadFromJsonAsync<InsuranceCompanyResponse>();
            comp.Should().NotBeNull();
            comp!.CompanyName.Should().Be("Bupa Egypt Insurance");

            // 2. Create Insurance Plan (Gold Tier 80% coverage with 50 EGP co-pay)
            var planReq = new CreateInsurancePlanRequest(
                InsuranceCompanyId: comp.Id,
                PlanName: "Gold Care Network",
                NetworkTier: "Tier 1",
                CoveragePercentage: 80.0m,
                FixedCoPayEGP: 50.0m,
                AnnualDeductibleEGP: 500.0m,
                MaxAnnualBenefitEGP: 200000.0m,
                RequiresPriorAuthForSurgery: true,
                RequiresPriorAuthForRadiology: false
            );

            var planRes = await acctClient.PostAsJsonAsync("/api/billing/insurance/plans", planReq);
            planRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var plan = await planRes.Content.ReadFromJsonAsync<InsurancePlanResponse>();
            plan.Should().NotBeNull();
            plan!.CoveragePercentage.Should().Be(80.0m);
            plan.FixedCoPayEGP.Should().Be(50.0m);

            // 3. Enroll Patient A into Policy
            var polReq = new EnrollPatientPolicyRequest(
                InsurancePlanId: plan.Id,
                PolicyNumber: $"POL-{Guid.NewGuid().ToString()[..8]}",
                MemberId: $"MEM-{Guid.NewGuid().ToString()[..8]}",
                StartDate: DateTime.UtcNow.AddMonths(-1),
                EndDate: DateTime.UtcNow.AddMonths(11)
            );

            var polRes = await acctClient.PostAsJsonAsync($"/api/billing/patients/{CustomWebApplicationFactory.PatientAPatientId}/policies", polReq);
            polRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var policy = await polRes.Content.ReadFromJsonAsync<PatientInsurancePolicyResponse>();
            policy.Should().NotBeNull();
            policy!.CoveragePercentage.Should().Be(80.0m);
            policy.IsActive.Should().BeTrue();
        }
    }
}

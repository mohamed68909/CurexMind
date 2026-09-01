using CurexMind.API.Contracts.Billing;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ServiceChargeAggregationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ServiceChargeAggregationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndAccountant_CanCaptureAndAggregatePatientServiceCharges()
        {
            // Arrange
            var docClient = _factory.CreateDoctorClient();
            var acctClient = _factory.CreateAccountantClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Capture Consultation Charge
            var charge1 = new CreateBillingChargeRequest(
                PatientId: patientId,
                EncounterId: null,
                EmergencyVisitId: null,
                StayId: null,
                SurgeryBookingId: null,
                Category: ChargeCategory.Consultation,
                ServiceCode: "CONS-CARDIO",
                Description: "Specialist Cardiology Consultation Fee",
                Quantity: 1,
                UnitPriceEGP: 400.0m
            );
            var res1 = await docClient.PostAsJsonAsync("/api/billing/charges", charge1);
            res1.StatusCode.Should().Be(HttpStatusCode.Created);

            // 2. Capture Lab Charge
            var charge2 = new CreateBillingChargeRequest(
                PatientId: patientId,
                EncounterId: null,
                EmergencyVisitId: null,
                StayId: null,
                SurgeryBookingId: null,
                Category: ChargeCategory.Laboratory,
                ServiceCode: "LAB-LIPID",
                Description: "Comprehensive Lipid Profile Panel",
                Quantity: 1,
                UnitPriceEGP: 350.0m
            );
            var res2 = await docClient.PostAsJsonAsync("/api/billing/charges", charge2);
            res2.StatusCode.Should().Be(HttpStatusCode.Created);

            // 3. Query Unbilled Charges Ledger
            var ledgerRes = await acctClient.GetAsync($"/api/billing/patients/{patientId}/unbilled-charges");
            ledgerRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var ledger = await ledgerRes.Content.ReadFromJsonAsync<List<BillingChargeResponse>>();
            ledger.Should().NotBeNull();
            ledger!.Should().Contain(c => c.ServiceCode == "CONS-CARDIO" && c.TotalAmountEGP == 400.0m);
            ledger!.Should().Contain(c => c.ServiceCode == "LAB-LIPID" && c.TotalAmountEGP == 350.0m);
        }
    }
}

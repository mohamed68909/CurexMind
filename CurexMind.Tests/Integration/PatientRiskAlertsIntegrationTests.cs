using CurexMind.API.Contracts.MedicalRecords;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class PatientRiskAlertsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PatientRiskAlertsIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task NurseAndDoctor_CanCreateAndResolvePatientRiskAlerts()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Nurse creates a Fall Risk Alert
            var alertReq = new CreatePatientRiskAlertRequest(
                AlertType: RiskAlertType.FallRisk,
                Severity: RiskAlertSeverity.High,
                Description: "High fall risk due to recent knee surgery and post-anesthesia dizziness"
            );

            var createRes = await nurseClient.PostAsJsonAsync($"/api/medical-records/patients/{patientId}/risk-alerts", alertReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdAlert = await createRes.Content.ReadFromJsonAsync<PatientRiskAlertResponse>();
            createdAlert.Should().NotBeNull();
            createdAlert!.AlertType.Should().Be(RiskAlertType.FallRisk);
            createdAlert.IsActive.Should().BeTrue();

            // 2. Doctor queries active risk alerts
            var getAlertsRes = await doctorClient.GetAsync($"/api/medical-records/patients/{patientId}/risk-alerts?activeOnly=true");
            getAlertsRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var alerts = await getAlertsRes.Content.ReadFromJsonAsync<List<PatientRiskAlertResponse>>();
            alerts.Should().NotBeNull();
            alerts!.Should().Contain(a => a.Id == createdAlert.Id && a.IsActive);

            // 3. Doctor resolves the alert upon discharge
            var resolveReq = new ResolvePatientRiskAlertRequest(
                ResolutionNotes: "Patient fully mobilized and ambulating independently without assistance."
            );

            var resolveRes = await doctorClient.PutAsJsonAsync($"/api/medical-records/risk-alerts/{createdAlert.Id}/resolve", resolveReq);
            resolveRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var resolvedAlert = await resolveRes.Content.ReadFromJsonAsync<PatientRiskAlertResponse>();
            resolvedAlert.Should().NotBeNull();
            resolvedAlert!.IsActive.Should().BeFalse();
            resolvedAlert.ResolutionNotes.Should().Contain("ambulating independently");
        }
    }
}

using CurexMind.API.Contracts.EMR;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ClinicalDecisionSupportCdssIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ClinicalDecisionSupportCdssIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Cdss_CanEvaluateQsofaSepsisAndAki_AndDoctorCanAcknowledge()
        {
            // Arrange
            var docClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Evaluate CDSS Rules: qSOFA Sepsis (RR 24, SBP 95, GCS 13) + AKI (Creatinine 2.4 vs Baseline 1.2)
            var cdssReq = new EvaluateCdssRulesRequest(
                TemperatureCelsius: 38.9,
                HeartRateBpm: 125,
                RespiratoryRate: 24,
                BloodPressureSystolic: 95,
                BloodPressureDiastolic: 55,
                OxygenSaturationSpo2: 91.0,
                GlasgowComaScaleGcs: 13,
                CurrentSerumCreatinineMgDl: 2.4m,
                BaselineSerumCreatinineMgDl: 1.2m,
                PrescribedMedicationActiveIngredients: new List<string> { "Vancomycin", "Gentamicin" }
            );

            var evalRes = await docClient.PostAsJsonAsync($"/api/emr/patients/{patientId}/cdss/evaluate", cdssReq);
            evalRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var alerts = await evalRes.Content.ReadFromJsonAsync<List<PatientCdssAlertResponse>>();
            alerts.Should().NotBeNull();
            alerts!.Should().HaveCountGreaterOrEqualTo(2);
            alerts!.Should().Contain(a => a.RuleType == CdssRuleType.SepsisEarlyWarning_qSOFA && a.Severity == CdssAlertSeverity.CriticalHighRisk);
            alerts!.Should().Contain(a => a.RuleType == CdssRuleType.AcuteKidneyInjury_AKI && a.Severity == CdssAlertSeverity.SevereWarning);

            var sepsisAlert = alerts.First(a => a.RuleType == CdssRuleType.SepsisEarlyWarning_qSOFA);

            // 2. Doctor Acknowledges / Overrides Sepsis Alert with Treatment Justification
            var ackReq = new AcknowledgeCdssAlertRequest(
                DoctorId: CustomWebApplicationFactory.DoctorDoctorId,
                OverrideReason: "Sepsis 1-hour bundle initiated: Blood cultures drawn, 2L IV Plasmalyte running, IV Meropenem administered."
            );

            var ackRes = await docClient.PostAsJsonAsync($"/api/emr/cdss/alerts/{sepsisAlert.Id}/acknowledge", ackReq);
            ackRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var ackAlert = await ackRes.Content.ReadFromJsonAsync<PatientCdssAlertResponse>();
            ackAlert.Should().NotBeNull();
            ackAlert!.IsAcknowledged.Should().BeTrue();
            ackAlert.OverrideReason.Should().Contain("Sepsis 1-hour bundle initiated");
        }

        [Fact]
        public async Task ScreenMedications_WhenCallerIsPatient_ReturnsForbidden()
        {
            // Arrange: Patient lacks Permissions.Emr.CdssEvaluate
            var patientClient = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            var req = new ScreenCandidateMedicationsRequest(
                CandidateMedications: new List<string> { "Aspirin 81mg" },
                IncludeActivePrescriptions: true);

            // Act
            var response = await patientClient.PostAsJsonAsync(
                $"/api/emr/patients/{CustomWebApplicationFactory.PatientAPatientId}/screen-medications",
                req);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}

using CurexMind.API.Contracts.Emergency;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class EmergencyRegistrationAndTriageIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public EmergencyRegistrationAndTriageIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ReceptionistAndNurse_CanRegisterAndTriageEmergencyPatient()
        {
            // Arrange
            var recepClient = _factory.CreateReceptionistClient();
            var nurseClient = _factory.CreateNurseClient();

            // 1. Rapid Emergency Registration of unidentified trauma patient
            var regReq = new RegisterEmergencyVisitRequest(
                PatientId: null,
                IsUnidentifiedPatient: true,
                TraumaAlias: "TRAUMA-MALE-RED-01",
                ChiefComplaint: "Severe polytrauma following motor vehicle accident. Unconscious.",
                ArrivalMode: "Ambulance",
                AssignedBayName: "Trauma Bay 1",
                BayType: EmergencyBayType.Trauma
            );

            var regRes = await recepClient.PostAsJsonAsync("/api/emergency/visits/register", regReq);
            regRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var visit = await regRes.Content.ReadFromJsonAsync<EmergencyVisitResponse>();
            visit.Should().NotBeNull();
            visit!.EmergencyAccessionNumber.Should().StartWith("EMG-");
            visit.IsUnidentifiedPatient.Should().BeTrue();
            visit.TraumaAlias.Should().Be("TRAUMA-MALE-RED-01");
            visit.Status.Should().Be(EmergencyVisitStatus.Arrived);

            // 2. Nurse Triage Assessment (ESI Level 1 Resuscitation due to shock / GCS 6)
            var triageReq = new RecordTriageAssessmentRequest(
                EsiLevel: EsiTriageLevel.Level1_Resuscitation,
                TemperatureCelsius: 35.8,
                HeartRateBpm: 142,
                BloodPressureSystolic: 75,
                BloodPressureDiastolic: 40,
                RespiratoryRate: 32,
                OxygenSaturationSpo2: 86.0,
                GlasgowComaScaleGcs: 6,
                PainScore0to10: null,
                TriageNotes: "Severe hemorrhagic shock, tachypneic, hypotensive, GCS 6. High risk red flags positive."
            );

            var triageRes = await nurseClient.PostAsJsonAsync($"/api/emergency/visits/{visit.Id}/triage", triageReq);
            triageRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var triage = await triageRes.Content.ReadFromJsonAsync<EmergencyTriageAssessmentResponse>();
            triage.Should().NotBeNull();
            triage!.EsiLevel.Should().Be(EsiTriageLevel.Level1_Resuscitation);
            triage.HasHighRiskRedFlags.Should().BeTrue();
        }
    }
}

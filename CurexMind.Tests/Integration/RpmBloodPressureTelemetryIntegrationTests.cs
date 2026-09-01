using CurexMind.API.Contracts.Telemedicine;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class RpmBloodPressureTelemetryIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public RpmBloodPressureTelemetryIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Patient_CanStreamBloodPressureTelemetry_AndTriggerHypertensiveCrisisAlert()
        {
            // Arrange
            var patClient = _factory.CreatePatientClient(CustomWebApplicationFactory.PatientAPatientId);
            var docClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Ingest Hypertensive Crisis BP Reading (195/115 mmHg)
            var bpReq = new IngestRpmReadingRequest(
                PatientId: patientId,
                DeviceType: RpmDeviceType.BloodPressureMonitor,
                DeviceSerialNumber: "OMRON-BLE-77182",
                PrimaryValue: 195.0m,
                SecondaryValue: 115.0m,
                UnitOfMeasure: "mmHg"
            );

            var res = await patClient.PostAsJsonAsync("/api/telemedicine/rpm/readings", bpReq);
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var reading = await res.Content.ReadFromJsonAsync<RpmReadingResponse>();
            reading.Should().NotBeNull();
            reading!.AlertSeverity.Should().Be(RpmAlertSeverity.CriticalPanicAlert);
            reading.AlertMessage.Should().Contain("HYPERTENSIVE CRISIS");

            // 2. Doctor retrieves patient RPM historical telemetry
            var historyRes = await docClient.GetAsync($"/api/telemedicine/rpm/patient/{patientId}");
            historyRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var history = await historyRes.Content.ReadFromJsonAsync<List<RpmReadingResponse>>();
            history.Should().NotBeNull();
            history.Should().Contain(r => r.Id == reading.Id && r.PrimaryValue == 195.0m && r.SecondaryValue == 115.0m);
        }
    }
}

using CurexMind.API.Contracts.Telemedicine;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class RemotePatientMonitoringRpmIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public RemotePatientMonitoringRpmIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Patient_CanStreamRpmGlucoseReading_AndTriggerPanicAlert()
        {
            // Arrange
            var patClient = _factory.CreatePatientClient(CustomWebApplicationFactory.PatientAPatientId);
            var docClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Ingest Severe Hypoglycemia Reading from Bluetooth Glucometer (48 mg/dL)
            var rpmReq = new IngestRpmReadingRequest(
                PatientId: patientId,
                DeviceType: RpmDeviceType.Glucometer,
                DeviceSerialNumber: "GLUCO-BT-88291",
                PrimaryValue: 48.0m,
                SecondaryValue: null,
                UnitOfMeasure: "mg/dL"
            );

            var res = await patClient.PostAsJsonAsync("/api/telemedicine/rpm/readings", rpmReq);
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var reading = await res.Content.ReadFromJsonAsync<RpmReadingResponse>();
            reading.Should().NotBeNull();
            reading!.AlertSeverity.Should().Be(RpmAlertSeverity.CriticalPanicAlert);
            reading.AlertMessage.Should().Contain("CRITICAL HYPOGLYCEMIA");
            reading.IsAcknowledgedByClinician.Should().BeFalse();

            // 2. Doctor views active clinical alerts
            var alertsRes = await docClient.GetAsync("/api/telemedicine/rpm/alerts");
            alertsRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var alerts = await alertsRes.Content.ReadFromJsonAsync<List<RpmReadingResponse>>();
            alerts.Should().Contain(a => a.Id == reading.Id && a.AlertSeverity == RpmAlertSeverity.CriticalPanicAlert);

            // 3. Doctor acknowledges panic alert and documents phone outreach
            var ackReq = new AcknowledgeRpmAlertRequest(
                ClinicianNotes: "Called patient immediately. Patient consumed orange juice and 3 glucose tablets. Recheck in 15 minutes."
            );

            var ackRes = await docClient.PostAsJsonAsync($"/api/telemedicine/rpm/alerts/{reading.Id}/acknowledge", ackReq);
            ackRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var ackReading = await ackRes.Content.ReadFromJsonAsync<RpmReadingResponse>();
            ackReading.Should().NotBeNull();
            ackReading!.IsAcknowledgedByClinician.Should().BeTrue();
            ackReading.AlertMessage.Should().Contain("Called patient immediately");
        }
    }
}

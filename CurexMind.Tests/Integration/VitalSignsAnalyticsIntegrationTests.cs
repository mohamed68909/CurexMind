using CurexMind.API.Contracts.MedicalRecords;
using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class VitalSignsAnalyticsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public VitalSignsAnalyticsIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanQueryVitalSignsTimeSeriesAndTrendsAnalytics()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // Record two vital sign readings (one hypertensive + fever spike)
            var reading1 = new RecordVitalSignsRequest(
                AppointmentId: null,
                SystolicBP: 120,
                DiastolicBP: 80,
                HeartRate: 72,
                RespiratoryRate: 16,
                TemperatureCelsius: 36.6m,
                OxygenSaturation: 98,
                HeightCm: 175,
                WeightKg: 70
            );

            var reading2 = new RecordVitalSignsRequest(
                AppointmentId: null,
                SystolicBP: 155,
                DiastolicBP: 95,
                HeartRate: 105,
                RespiratoryRate: 20,
                TemperatureCelsius: 38.6m,
                OxygenSaturation: 94,
                HeightCm: 175,
                WeightKg: 70,
                Notes: "Patient presenting with acute fever spike and tachycardia"
            );

            await doctorClient.PostAsJsonAsync($"/api/patients/{patientId}/vitals", reading1);
            await doctorClient.PostAsJsonAsync($"/api/patients/{patientId}/vitals", reading2);

            // Act
            var res = await doctorClient.GetAsync($"/api/medical-records/patients/{patientId}/vitals/analytics");

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var analytics = await res.Content.ReadFromJsonAsync<VitalSignsAnalyticsResponse>();
            analytics.Should().NotBeNull();
            analytics!.TotalReadings.Should().BeGreaterOrEqualTo(2);
            analytics.MaxSystolicBp.Should().BeGreaterOrEqualTo(155);
            analytics.HasHypertensiveReadings.Should().BeTrue();
            analytics.HasFeverSpikes.Should().BeTrue();
            analytics.HasTachycardia.Should().BeTrue();
            analytics.HasHypoxemia.Should().BeTrue();
        }
    }
}

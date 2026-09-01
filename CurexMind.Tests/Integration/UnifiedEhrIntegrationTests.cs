using CurexMind.API.Contracts.MedicalRecords;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class UnifiedEhrIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public UnifiedEhrIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanRetrieveUnifiedCentralEhr_WithCompositePatientData()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // Act
            var res = await doctorClient.GetAsync($"/api/medical-records/patients/{patientId}/unified-ehr");

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var ehr = await res.Content.ReadFromJsonAsync<UnifiedEhrResponse>();
            ehr.Should().NotBeNull();
            ehr!.PatientId.Should().Be(patientId);
            ehr.MedicalRecordNumber.Should().NotBeNullOrEmpty();
            ehr.Metrics.Should().NotBeNull();
        }
    }
}

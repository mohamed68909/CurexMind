using CurexMind.API.Contracts.ReceptionistWorkflow;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class DoctorAvailabilityDashboardIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DoctorAvailabilityDashboardIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Receptionist_CanViewDoctorAvailabilityDashboard()
        {
            // Arrange
            var receptionistClient = _factory.CreateReceptionistClient();

            // Act
            var res = await receptionistClient.GetAsync("/api/receptionist/doctors/availability-dashboard");

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var clinics = await res.Content.ReadFromJsonAsync<List<ClinicAvailabilityOverview>>();
            clinics.Should().NotBeNull();
            clinics!.Should().NotBeEmpty();

            var firstClinic = clinics.First();
            firstClinic.ClinicName.Should().NotBeNullOrEmpty();
            firstClinic.Doctors.Should().NotBeNull();
        }
    }
}

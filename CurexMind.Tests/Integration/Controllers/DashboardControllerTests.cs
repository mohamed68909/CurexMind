using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using Xunit;

namespace CurexMind.Tests.Integration.Controllers
{
    public class DashboardControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DashboardControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetReceptionistSummary_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetReceptionistSummary_WhenPatient_ReturnsForbidden()
        {
            // Arrange
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetReceptionistSummary_WhenAdmin_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}

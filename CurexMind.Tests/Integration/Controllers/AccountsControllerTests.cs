using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration.Controllers
{
    public class AccountsControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public AccountsControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetProfile_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync("/api/Accounts");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetProfile_WhenAuthenticated_ReturnsUserProfile()
        {
            // Arrange
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.GetAsync("/api/Accounts");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ChangePassword_WhenCurrentPasswordIncorrect_ReturnsBadRequest()
        {
            // Arrange
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            var request = new ChangePasswordRequest("WrongCurrentPassword!", "NewPassword123!");

            // Act
            var response = await client.PutAsJsonAsync("/api/Accounts/change-password", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}

using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Authentications.Requests;
using CurexMind.API.Contracts.Authentications.Respones;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ReceptionistRoleIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ReceptionistRoleIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Receptionist_CanLogin_AndReceiveReceptionistRole()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();
            var loginRequest = new SignInEmailRequest(
                "receptionist@test.curexmind.local",
                "ReceptionistPassword@123!"
            );

            // Act
            var response = await client.PostAsJsonAsync("/api/auth/sign-in", loginRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var authResult = await response.Content.ReadFromJsonAsync<AuthResponse>();
            authResult.Should().NotBeNull();
            authResult!.Token.Should().NotBeNullOrWhiteSpace();

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(authResult.Token);

            jwt.Claims.Should().Contain(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" && c.Value == DefaultRoles.Receptionist.Name);
        }

        [Fact]
        public async Task Receptionist_CannotAccessAdminOnlyResources()
        {
            // Arrange
            var receptionistClient = _factory.CreateReceptionistClient();

            // Act: try creating a doctor (Admin only)
            using var form = new MultipartFormDataContent();
            form.Add(new StringContent("Dr. Unauthorized"), "FullName");
            var response = await receptionistClient.PostAsync("/api/doctors", form);

            // Assert: 403 Forbidden
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}

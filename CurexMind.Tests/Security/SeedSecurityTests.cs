using CurexMind.API.Abstractions.Consts;
using CurexMind.Tests.Fixtures;
using CurexMind.Tests.Helpers;
using FluentAssertions;
using System.Net;
using System.Net.Http.Headers;
using Xunit;

namespace CurexMind.Tests.Security
{
    public class SeedSecurityTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public SeedSecurityTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Seed_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateUnauthenticatedClient();

            // Act
            var response = await client.PostAsync("/api/Seed", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized, "Unauthenticated requests to Seed endpoint must be rejected.");
        }

        [Fact]
        public async Task Seed_WhenAuthenticatedAsNonAdmin_ReturnsForbidden()
        {
            // Arrange
            var client = _factory.CreateClient();
            var token = TestJwtTokenFactory.GenerateToken(
                userId: Guid.NewGuid().ToString(),
                email: "patient@test.curexmind.local",
                roles: new[] { DefaultRoles.Patient.Name });

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.PostAsync("/api/Seed", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden, "Non-admin users must be forbidden from triggering database seed.");
        }

        [Fact]
        public async Task Seed_WhenAuthenticatedAsAdmin_IsAuthorized()
        {
            // Arrange
            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.PostAsync("/api/Seed", null);

            // Assert
            // Endpoint should be authorized (HTTP 200 OK under Testing environment)
            response.StatusCode.Should().Be(HttpStatusCode.OK, "Admin callers are authorized to access the seed endpoint in Testing environment.");
        }
    }
}

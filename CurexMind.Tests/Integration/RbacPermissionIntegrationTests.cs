using CurexMind.API.Abstractions.Consts;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class RbacPermissionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public RbacPermissionIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ProtectedEndpoint_WhenUnauthenticated_Returns401Unauthorized()
        {
            // Arrange
            var client = _factory.CreateUnauthenticatedClient();

            // Act: access a protected endpoint without token
            var response = await client.GetAsync("/api/appointments");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ProtectedEndpoint_WhenUserLacksRequiredRoleOrPermission_Returns403Forbidden()
        {
            // Arrange: create client with NO permissions and a non-admin role
            var client = _factory.CreateClientWithPermissions(
                userId: Guid.NewGuid().ToString(),
                email: "noperm@test.local",
                permissions: new[] { "SomeOther.Permission" });

            // Act: try accessing doctors management (which requires Admin / Users.Manage)
            using var form = new MultipartFormDataContent();
            var response = await client.PostAsync("/api/doctors", form);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task AdminUser_HasAllPermissions_CanAccessProtectedResources()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();

            // Act
            var response = await adminClient.GetAsync("/api/appointments?page=1&pageSize=10");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}

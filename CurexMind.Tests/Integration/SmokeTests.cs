using CurexMind.API.Data;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class SmokeTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public SmokeTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public void Api_StartsSuccessfully_UnderTestingEnvironment()
        {
            // Act
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetService<ApplicationDbContext>();

            // Assert
            dbContext.Should().NotBeNull();
        }

        [Fact]
        public void WebApplicationFactory_CanCreateHttpClient()
        {
            // Act
            var client = _factory.CreateClient();

            // Assert
            client.Should().NotBeNull();
        }

        [Fact]
        public async Task GetDoctors_PublicEndpoint_CanBeReached()
        {
            // Arrange
            var client = _factory.CreateUnauthenticatedClient();

            // Act
            var response = await client.GetAsync("/api/Doctors");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetAccounts_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateUnauthenticatedClient();

            // Act
            var response = await client.GetAsync("/api/Accounts");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetAccounts_WhenAuthenticated_ReturnsSuccess()
        {
            // Arrange
            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.GetAsync("/api/Accounts");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public void TestDatabase_InitializesSuccessfully()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Act & Assert
            db.Database.CanConnect().Should().BeTrue();
            db.Patients.Should().NotBeNull();
            db.Doctors.Should().NotBeNull();
            db.Users.Should().NotBeNull();
        }

        [Fact]
        public void TestDatabase_IsIsolatedFromProductionConfiguration()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Assert
            db.Database.ProviderName.Should().NotBe("Microsoft.EntityFrameworkCore.SqlServer", "Test database must use isolated in-memory provider and never production SQL Server.");
        }
    }
}

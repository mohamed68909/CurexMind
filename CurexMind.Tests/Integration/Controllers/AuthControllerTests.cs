using CurexMind.API.Contracts.Authentications.Requests;
using CurexMind.API.Entities;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration.Controllers
{
    public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public AuthControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task SignIn_WhenCredentialsAreInvalid_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();
            var request = new SignInEmailRequest("nonexistent@user.com", "WrongPassword123!");

            // Act
            var response = await client.PostAsJsonAsync("/api/Auth/sign-in", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task SignUp_WhenValid_RegistersUserAndReturnsOk()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();
            var email = $"newpatient_{Guid.NewGuid():N}@test.local";
            var request = new SignUpRequest(
                FullName: "Integration Test Patient",
                Email: email,
                UserName: $"user_{Guid.NewGuid():N}"[..12],
                Password: "Password123!",
                ConfirmPassword: "Password123!",
                Address: "123 Test Street",
                PhoneNumber: "01012345678"
            );

            // Act
            var response = await client.PostAsJsonAsync("/api/Auth/sign-up", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task SignUp_WhenEmailAlreadyExists_ReturnsConflictOrBadRequest()
        {
            // Arrange
            var email = $"dup_{Guid.NewGuid():N}@test.local";
            using (var scope = _factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var user = new ApplicationUser
                {
                    FullName = "Existing User",
                    Email = email,
                    UserName = email,
                    PhoneNumber = "01099999999"
                };
                await userManager.CreateAsync(user, "Password123!");
            }

            var client = _factory.CreateAnonymousClient();
            var request = new SignUpRequest(
                FullName: "Duplicate User",
                Email: email,
                UserName: "duplicate_user",
                Password: "Password123!",
                ConfirmPassword: "Password123!",
                Address: "Street",
                PhoneNumber: "01099999999"
            );

            // Act
            var response = await client.PostAsJsonAsync("/api/Auth/sign-up", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task Revoke_WhenTokenIsInvalid_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();
            var request = new LogOutRequest("invalid_token_xyz", "invalid_refresh_token_xyz");

            // Act
            var response = await client.PostAsJsonAsync("/api/Auth/revoke-refresh-token", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}

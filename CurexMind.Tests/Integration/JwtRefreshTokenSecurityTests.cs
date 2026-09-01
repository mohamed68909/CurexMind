using CurexMind.API.Contracts.Authentications.Requests;
using CurexMind.API.Contracts.Authentications.Respones;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Services.Interface;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class JwtRefreshTokenSecurityTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public JwtRefreshTokenSecurityTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task RefreshToken_Rotation_AndReuseDetection_RevokesAllTokensOnReuse()
        {
            // Arrange: Login as Admin
            var client = _factory.CreateAnonymousClient();
            var loginResponse = await client.PostAsJsonAsync("/api/auth/sign-in", new SignInEmailRequest(
                "admin@test.curexmind.local",
                "AdminPassword@123!"
            ));

            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var auth1 = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
            auth1.Should().NotBeNull();
            var initialRefreshToken = auth1!.RefreshToken;

            // Act 1: Use refresh token to get a new pair (Rotation)
            var refreshResponse1 = await client.PostAsJsonAsync("/api/auth/refresh-token", new RefreshTokenRequest(
                initialRefreshToken
            ));

            refreshResponse1.StatusCode.Should().Be(HttpStatusCode.OK);
            var auth2 = await refreshResponse1.Content.ReadFromJsonAsync<AuthResponse>();
            auth2.Should().NotBeNull();
            auth2!.RefreshToken.Should().NotBe(initialRefreshToken);

            // Act 2: Attempt to REUSE the initial (now revoked) refresh token
            var reuseResponse = await client.PostAsJsonAsync("/api/auth/refresh-token", new RefreshTokenRequest(
                initialRefreshToken
            ));

            // Assert: Rejected as already revoked / reuse attack
            reuseResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            // Act 3: Verify that after the reuse attack, the newest active token was also revoked for security
            var subsequentRefreshResponse = await client.PostAsJsonAsync("/api/auth/refresh-token", new RefreshTokenRequest(
                auth2.RefreshToken
            ));

            subsequentRefreshResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task TokenCleanup_RemovesExpiredAndOldRevokedTokens()
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

            // Seed an expired token and old revoked token
            var oldUser = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "cleanuptest@test.local",
                Email = "cleanuptest@test.local",
                FullName = "Cleanup Test",
                EmailConfirmed = true
            };

            oldUser.RefreshTokens.Add(new RefreshToken
            {
                Token = "expired-token-123",
                ExpiresOn = DateTime.UtcNow.AddDays(-10),
                RevokedOn = null
            });

            oldUser.RefreshTokens.Add(new RefreshToken
            {
                Token = "old-revoked-token-456",
                ExpiresOn = DateTime.UtcNow.AddDays(10),
                RevokedOn = DateTime.UtcNow.AddDays(-8)
            });

            db.Users.Add(oldUser);
            await db.SaveChangesAsync();

            // Act: Run cleanup
            var cleanedCount = await authService.CleanupExpiredTokensAsync(CancellationToken.None);

            // Assert: At least 2 tokens cleaned
            cleanedCount.Should().BeGreaterOrEqualTo(2);
        }
    }
}

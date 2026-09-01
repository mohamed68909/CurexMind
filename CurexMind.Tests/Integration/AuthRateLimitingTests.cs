using CurexMind.API.Contracts.Authentications.Requests;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class AuthRateLimitingTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public AuthRateLimitingTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ExceedingRateLimit_Returns429TooManyRequests_WithStandardProblemDetails()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();
            var signInRequest = new SignInEmailRequest(
                "wrong@test.curexmind.local",
                "WrongPassword@123!"
            );

            HttpResponseMessage? lastResponse = null;

            // Act: Send multiple requests exceeding the limit (PermitLimit = 5 per minute)
            for (int i = 0; i < 7; i++)
            {
                lastResponse = await client.PostAsJsonAsync("/api/auth/sign-in", signInRequest);
            }

            // Assert
            lastResponse.Should().NotBeNull();
            lastResponse!.StatusCode.Should().Be((HttpStatusCode)StatusCodes.Status429TooManyRequests);

            var problem = await lastResponse.Content.ReadFromJsonAsync<ProblemDetails>();
            problem.Should().NotBeNull();
            problem!.Status.Should().Be(429);
            problem.Title.Should().Be("Too Many Requests");
        }
    }
}

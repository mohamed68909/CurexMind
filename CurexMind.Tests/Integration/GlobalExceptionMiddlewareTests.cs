using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class GlobalExceptionMiddlewareTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public GlobalExceptionMiddlewareTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Request_Sets_AndPreserves_CorrelationIdHeader()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();
            var customCorrelationId = "my-custom-test-correlation-id-999";
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/doctors");
            request.Headers.Add("X-Correlation-ID", customCorrelationId);

            // Act
            var response = await client.SendAsync(request);

            // Assert
            response.Headers.Should().ContainKey("X-Correlation-ID");
            response.Headers.GetValues("X-Correlation-ID").First().Should().Be(customCorrelationId);
        }

        [Fact]
        public async Task Request_WithoutCorrelationId_GeneratesNewCorrelationIdHeader()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync("/api/doctors");

            // Assert
            response.Headers.Should().ContainKey("X-Correlation-ID");
            response.Headers.GetValues("X-Correlation-ID").First().Should().NotBeNullOrWhiteSpace();
        }
    }
}

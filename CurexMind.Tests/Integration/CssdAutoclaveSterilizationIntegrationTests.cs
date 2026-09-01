using CurexMind.API.Contracts.Inventory;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class CssdAutoclaveSterilizationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public CssdAutoclaveSterilizationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Nurse_CanRecordCssdSterilizationCycleWithBiologicalIndicator()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();

            // Act: Record Autoclave Steam Sterilization Cycle
            var cycleReq = new CreateCssdCycleRequest(
                AutoclaveMachineId: "AUTOCLAVE-SURG-01",
                Method: SterilizationMethod.SteamAutoclave,
                SterilizationTemperatureC: 134.5m,
                SterilizationPressurePsi: 30.2m,
                CycleDurationMinutes: 45,
                BiologicalIndicatorPassed: true,
                ChemicalIndicatorPassed: true,
                SterilePacksCount: 18,
                Notes: "Laparoscopic Instrument Trays & Major Orthopedic Sets"
            );

            var res = await nurseClient.PostAsJsonAsync("/api/inventory/cssd/cycles", cycleReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var cycle = await res.Content.ReadFromJsonAsync<CssdCycleResponse>();
            cycle.Should().NotBeNull();
            cycle!.CycleResult.Should().Be(SterilizationCycleResult.Passed);
            cycle.BiologicalIndicatorPassed.Should().BeTrue();
            cycle.SterilePacksCount.Should().Be(18);
            cycle.SterileExpiryDate.Should().BeAfter(DateTime.UtcNow.AddDays(25));
        }
    }
}

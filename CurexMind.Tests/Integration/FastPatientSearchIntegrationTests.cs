using CurexMind.API.Contracts.ReceptionistWorkflow;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class FastPatientSearchIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public FastPatientSearchIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Receptionist_CanSearchPatientsFast_ByMultiIndex()
        {
            // Arrange
            var receptionistClient = _factory.CreateReceptionistClient();

            // Act 1: Search by partial name
            var searchByNameRes = await receptionistClient.GetAsync("/api/receptionist/patients/fast-search?query=Patient");
            searchByNameRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var resultsByName = await searchByNameRes.Content.ReadFromJsonAsync<List<FastPatientSearchResult>>();
            resultsByName.Should().NotBeNull();
            resultsByName!.Should().NotBeEmpty();

            // Act 2: Search by MRN substring
            var firstMRN = resultsByName.First().MedicalRecordNumber;
            var mrnSub = firstMRN[..Math.Min(10, firstMRN.Length)];
            var searchByMrnRes = await receptionistClient.GetAsync($"/api/receptionist/patients/fast-search?query={mrnSub}");
            searchByMrnRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var resultsByMrn = await searchByMrnRes.Content.ReadFromJsonAsync<List<FastPatientSearchResult>>();
            resultsByMrn.Should().NotBeNull();
            resultsByMrn!.Should().Contain(p => p.MedicalRecordNumber == firstMRN);
        }
    }
}

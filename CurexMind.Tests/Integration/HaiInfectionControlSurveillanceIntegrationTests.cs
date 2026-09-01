using CurexMind.API.Contracts.Quality;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class HaiInfectionControlSurveillanceIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public HaiInfectionControlSurveillanceIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task InfectionControlNurse_CanRegisterHaiSurveillanceCase()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // Act: Register CLABSI Infection Record
            var haiReq = new CreateHaiRecordRequest(
                PatientId: patientId,
                InfectionType: HaiType.CLABSI_Bloodstream,
                PathogenIdentified: "Methicillin-Resistant Staphylococcus aureus (MRSA)",
                AntibiogramSensitivity: "Sensitive: Vancomycin (MIC 1.0), Linezolid, Daptomycin | Resistant: Oxacillin, Ampicillin, Cefazolin",
                DepartmentWard: "Intensive Care Unit (ICU)",
                DeviceDaysCount: 8,
                IsInfectionControlled: true,
                Notes: "Central line removed immediately. Tip sent for quantitative culture. Target IV Vancomycin trough 15-20 mcg/mL."
            );

            var res = await nurseClient.PostAsJsonAsync("/api/quality/hai/surveillance", haiReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var record = await res.Content.ReadFromJsonAsync<HaiRecordResponse>();
            record.Should().NotBeNull();
            record!.InfectionType.Should().Be(HaiType.CLABSI_Bloodstream);
            record.PathogenIdentified.Should().Contain("MRSA");
            record.DeviceDaysCount.Should().Be(8);
            record.IsInfectionControlled.Should().BeTrue();
        }
    }
}

using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class EncounterTimelineIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public EncounterTimelineIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanRetrievePatientLongitudinalTimeline_WithVisits()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var doctorId = CustomWebApplicationFactory.DoctorId;
            var clinicId = CustomWebApplicationFactory.CardiologyClinicId;

            // Create a consultation encounter
            var encounterReq = new CreateClinicalEncounterRequest(
                PatientId: patientId,
                DoctorId: doctorId,
                ClinicId: clinicId,
                ChiefComplaint: "Annual cardiovascular checkup",
                PrimaryDiagnosisCode: "Z00.00",
                PrimaryDiagnosisName: "General adult medical examination without abnormal findings"
            );

            var res = await doctorClient.PostAsJsonAsync("/api/clinical-encounters", encounterReq);
            res.StatusCode.Should().Be(HttpStatusCode.Created);

            // Act: Fetch patient timeline
            var timelineRes = await doctorClient.GetAsync($"/api/patients/{patientId}/encounters/timeline");

            // Assert
            timelineRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var timeline = await timelineRes.Content.ReadFromJsonAsync<List<EncounterTimelineItemResponse>>();
            timeline.Should().NotBeNull();
            timeline!.Should().NotBeEmpty();
            timeline.Should().Contain(e => e.ChiefComplaint == "Annual cardiovascular checkup");
        }
    }
}

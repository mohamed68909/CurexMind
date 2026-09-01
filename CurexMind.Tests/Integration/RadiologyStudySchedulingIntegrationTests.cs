using CurexMind.API.Contracts.Radiology;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class RadiologyStudySchedulingIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public RadiologyStudySchedulingIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndRadiographer_CanScheduleStudyAndQueryModalityWorklist()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var roomId = CustomWebApplicationFactory.ImagingRoomId;
            var scheduledTime = DateTime.UtcNow.AddDays(1);

            // 1. Schedule MRI Study
            var scheduleReq = new ScheduleRadiologyStudyRequest(
                PatientId: patientId,
                DiagnosticOrderId: null,
                ModalityType: ModalityType.MRI,
                StudyDescription: "MRI Lumbar Spine with and without IV Contrast",
                RoomId: roomId,
                ScheduledAt: scheduledTime,
                Priority: StudyPriority.Routine
            );

            var scheduleRes = await doctorClient.PostAsJsonAsync("/api/radiology/studies", scheduleReq);
            scheduleRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var study = await scheduleRes.Content.ReadFromJsonAsync<RadiologyStudyResponse>();
            study.Should().NotBeNull();
            study!.AccessionNumber.Should().StartWith("RAD-");
            study.ModalityType.Should().Be(ModalityType.MRI);
            study.Status.Should().Be(RadiologyStudyStatus.Scheduled);

            // 2. Query Modality Worklist (MWL) for MRI
            var mwlRes = await doctorClient.GetAsync("/api/radiology/studies/worklist?modalityType=MRI&status=Scheduled");
            mwlRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var mwl = await mwlRes.Content.ReadFromJsonAsync<List<RadiologyStudyResponse>>();
            mwl.Should().NotBeNull();
            mwl!.Should().Contain(s => s.Id == study.Id);
        }
    }
}

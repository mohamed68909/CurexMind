using CurexMind.API.Contracts.Radiology;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class DicomAcquisitionAndViewerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DicomAcquisitionAndViewerIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Radiographer_CanAcquireStudy_AndGenerateDicomViewerUrl()
        {
            // Arrange
            var techClient = _factory.CreateLabTechnicianClient(); // Acts as Radiographer / Imaging Tech
            var studyId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var study = new RadiologyStudy
                {
                    Id = studyId,
                    AccessionNumber = $"RAD-{DateTime.UtcNow:yyyyMM}-33001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    ModalityType = ModalityType.CT,
                    StudyDescription = "CT Chest Abdomen Pelvis with IV Contrast",
                    RoomId = CustomWebApplicationFactory.ImagingRoomId,
                    ScheduledAt = DateTime.UtcNow,
                    Priority = StudyPriority.Urgent,
                    Status = RadiologyStudyStatus.Scheduled
                };
                db.RadiologyStudies.Add(study);
                await db.SaveChangesAsync();
            }

            var acquireReq = new AcquireStudyRequest(
                StudyInstanceUid: "1.2.840.113619.2.55.3.60324838.892",
                SeriesCount: 5,
                InstanceCount: 420,
                RadiationDoseDlp: 650.5,
                DicomViewerUrl: "https://pacs.curexmind.local/viewer/RAD-202608-33001"
            );

            // Act: Radiographer submits acquisition
            var res = await techClient.PostAsJsonAsync($"/api/radiology/studies/{studyId}/acquire", acquireReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var studyDto = await res.Content.ReadFromJsonAsync<RadiologyStudyResponse>();
            studyDto.Should().NotBeNull();
            studyDto!.Status.Should().Be(RadiologyStudyStatus.Acquired);
            studyDto.StudyInstanceUid.Should().Be("1.2.840.113619.2.55.3.60324838.892");
            studyDto.InstanceCount.Should().Be(420);
            studyDto.RadiationDoseDlp.Should().Be(650.5);
            studyDto.DicomViewerUrl.Should().Be("https://pacs.curexmind.local/viewer/RAD-202608-33001");
        }
    }
}

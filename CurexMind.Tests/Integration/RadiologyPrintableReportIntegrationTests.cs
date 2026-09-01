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
    public class RadiologyPrintableReportIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public RadiologyPrintableReportIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndTech_CanGenerateFormattedPrintableRadiologyReport()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var studyId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var study = new RadiologyStudy
                {
                    Id = studyId,
                    AccessionNumber = $"RAD-{DateTime.UtcNow:yyyyMM}-44001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    ModalityType = ModalityType.XRay,
                    StudyDescription = "Chest PA and Lateral Views",
                    Status = RadiologyStudyStatus.Reported,
                    ScheduledAt = DateTime.UtcNow.AddHours(-3),
                    AcquiredAt = DateTime.UtcNow.AddHours(-2),
                    StudyInstanceUid = "1.2.840.10008.5.1.4.1.1.1"
                };
                db.RadiologyStudies.Add(study);

                var report = new RadiologyReport
                {
                    Id = Guid.NewGuid(),
                    RadiologyStudyId = studyId,
                    ClinicalIndication = "Productive cough and fever for 4 days.",
                    Technique = "Upright PA and lateral projections of the chest.",
                    ComparisonStudy = "None",
                    Findings = "Focal consolidation in the right middle lobe with air bronchograms. Lungs are otherwise clear. Cardiac silhouette is within normal limits.",
                    Impression = "Right middle lobe consolidation consistent with community-acquired pneumonia.",
                    RadsClassificationType = RadsClassificationType.None,
                    IsCriticalFinding = false,
                    ReportedAt = DateTime.UtcNow.AddHours(-1)
                };
                db.RadiologyReports.Add(report);

                await db.SaveChangesAsync();
            }

            // Act: Generate printable report
            var res = await doctorClient.GetAsync($"/api/radiology/studies/{studyId}/report/print");

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var reportDto = await res.Content.ReadFromJsonAsync<RadiologyReportPrintResponse>();
            reportDto.Should().NotBeNull();
            reportDto!.AccessionNumber.Should().Be($"RAD-{DateTime.UtcNow:yyyyMM}-44001");
            reportDto.ModalityType.Should().Be(ModalityType.XRay);
            reportDto.PrintableHtmlReport.Should().Contain("Department of Diagnostic Radiology");
            reportDto.PrintableHtmlReport.Should().Contain("Chest PA and Lateral Views");
            reportDto.PrintableHtmlReport.Should().Contain("Right middle lobe consolidation");
        }
    }
}

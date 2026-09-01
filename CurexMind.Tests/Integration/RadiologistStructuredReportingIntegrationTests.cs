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
    public class RadiologistStructuredReportingIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public RadiologistStructuredReportingIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Radiologist_CanCreateStructuredReport_WithBiRadsClassification()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient(); // Acts as Radiologist
            var studyId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var study = new RadiologyStudy
                {
                    Id = studyId,
                    AccessionNumber = $"RAD-{DateTime.UtcNow:yyyyMM}-22001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    ModalityType = ModalityType.Mammography,
                    StudyDescription = "Bilateral Screening Digital Diagnostic Mammography",
                    Status = RadiologyStudyStatus.Acquired
                };
                db.RadiologyStudies.Add(study);
                await db.SaveChangesAsync();
            }

            var reportReq = new CreateRadiologyReportRequest(
                ClinicalIndication: "Annual screening in 52-year-old female with family history of breast cancer.",
                Technique: "Standard CC and MLO views of both breasts with digital tomosynthesis.",
                ComparisonStudy: "Prior mammogram dated 14 months ago.",
                Findings: "Scattered areas of fibroglandular density (ACR Type B). No suspicious dominant masses, architectural distortion, or clustered microcalcifications. Symmetric bilateral benign vascular calcifications noted.",
                Impression: "Benign screening mammogram with no evidence of malignancy.",
                RadsClassificationType: RadsClassificationType.BI_RADS,
                RadsScore: "BI-RADS 2 (Benign)",
                IsCriticalFinding: false
            );

            // Act: Submit report
            var res = await doctorClient.PostAsJsonAsync($"/api/radiology/studies/{studyId}/report", reportReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var report = await res.Content.ReadFromJsonAsync<RadiologyReportResponse>();
            report.Should().NotBeNull();
            report!.RadsClassificationType.Should().Be(RadsClassificationType.BI_RADS);
            report.RadsScore.Should().Be("BI-RADS 2 (Benign)");
            report.Impression.Should().Contain("Benign screening mammogram");
        }
    }
}

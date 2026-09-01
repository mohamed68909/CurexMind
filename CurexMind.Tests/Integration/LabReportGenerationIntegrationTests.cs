using CurexMind.API.Contracts.Laboratory;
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
    public class LabReportGenerationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public LabReportGenerationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndLabTech_CanGenerateFormattedPrintableLabReport()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var specimenId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var specimen = new LabSpecimen
                {
                    Id = specimenId,
                    AccessionNumber = $"LAB-{DateTime.UtcNow:yyyyMM}-55001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    SpecimenType = SpecimenType.WholeBlood,
                    CollectionTube = "EDTA K2 (Lavender)",
                    CollectedAt = DateTime.UtcNow.AddHours(-2),
                    ReceivedAt = DateTime.UtcNow.AddHours(-1),
                    Status = SpecimenStatus.Completed
                };
                db.LabSpecimens.Add(specimen);

                var hgbResult = new LabTestParameterResult
                {
                    Id = Guid.NewGuid(),
                    LabSpecimenId = specimenId,
                    ParameterCode = "HGB",
                    ParameterName = "Hemoglobin",
                    NumericValue = 13.8m,
                    Unit = "g/dL",
                    ReferenceRangeLow = 12.0m,
                    ReferenceRangeHigh = 16.0m,
                    Flag = ResultFlag.Normal,
                    PerformedAt = DateTime.UtcNow.AddHours(-1)
                };
                db.LabTestParameterResults.Add(hgbResult);

                var wbcResult = new LabTestParameterResult
                {
                    Id = Guid.NewGuid(),
                    LabSpecimenId = specimenId,
                    ParameterCode = "WBC",
                    ParameterName = "White Blood Cell Count",
                    NumericValue = 14.5m,
                    Unit = "x10^9/L",
                    ReferenceRangeLow = 4.0m,
                    ReferenceRangeHigh = 11.0m,
                    Flag = ResultFlag.AbnormalHigh,
                    PerformedAt = DateTime.UtcNow.AddHours(-1)
                };
                db.LabTestParameterResults.Add(wbcResult);

                var report = new LabVerificationReport
                {
                    Id = Guid.NewGuid(),
                    LabSpecimenId = specimenId,
                    IsVerified = true,
                    VerifiedAt = DateTime.UtcNow,
                    PathologistComments = "Mild leukocytosis, correlated with patient clinical presentation."
                };
                db.LabVerificationReports.Add(report);

                await db.SaveChangesAsync();
            }

            // Act: Request printable lab report
            var res = await doctorClient.GetAsync($"/api/lab/specimens/{specimenId}/report");

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var reportDto = await res.Content.ReadFromJsonAsync<LabReportPrintResponse>();
            reportDto.Should().NotBeNull();
            reportDto!.AccessionNumber.Should().Be($"LAB-{DateTime.UtcNow:yyyyMM}-55001");
            reportDto.Results.Count.Should().Be(2);
            reportDto.PrintableHtmlReport.Should().Contain("CurexMind Medical Center & Laboratory");
            reportDto.PrintableHtmlReport.Should().Contain("Hemoglobin");
            reportDto.PrintableHtmlReport.Should().Contain("White Blood Cell Count");
            reportDto.PrintableHtmlReport.Should().Contain("Mild leukocytosis");
        }
    }
}

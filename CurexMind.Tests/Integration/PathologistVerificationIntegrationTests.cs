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
    public class PathologistVerificationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PathologistVerificationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Pathologist_CanVerifyReport_AndPhysicianCanAcknowledgePanicAlert()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient(); // Pathologist / Physician
            var specimenId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var specimen = new LabSpecimen
                {
                    Id = specimenId,
                    AccessionNumber = $"LAB-{DateTime.UtcNow:yyyyMM}-66001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    SpecimenType = SpecimenType.Serum,
                    CollectionTube = "SST Gel (Gold)",
                    CollectedAt = DateTime.UtcNow,
                    Status = SpecimenStatus.Processing
                };
                db.LabSpecimens.Add(specimen);

                // Critical Panic value: Potassium 7.2 mmol/L
                var panicResult = new LabTestParameterResult
                {
                    Id = Guid.NewGuid(),
                    LabSpecimenId = specimenId,
                    ParameterCode = "K",
                    ParameterName = "Serum Potassium",
                    NumericValue = 7.2m,
                    Unit = "mmol/L",
                    ReferenceRangeLow = 3.5m,
                    ReferenceRangeHigh = 5.1m,
                    CriticalHigh = 6.0m,
                    Flag = ResultFlag.CriticalPanicHigh,
                    PerformedAt = DateTime.UtcNow
                };
                db.LabTestParameterResults.Add(panicResult);

                await db.SaveChangesAsync();
            }

            // 1. Pathologist verifies report
            var verifyReq = new VerifyLabReportRequest(
                PathologistComments: "Severe hyperkalemia confirmed upon repeat run on Cobas c501 analyzer. Immediate clinical attention required."
            );

            var verifyRes = await doctorClient.PostAsJsonAsync($"/api/lab/specimens/{specimenId}/verify", verifyReq);
            verifyRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var report = await verifyRes.Content.ReadFromJsonAsync<LabVerificationResponse>();
            report.Should().NotBeNull();
            report!.IsVerified.Should().BeTrue();
            report.HasPanicValues.Should().BeTrue();
            report.IsPanicAlertNotified.Should().BeTrue();

            // 2. Attending Physician acknowledges panic value alert
            var ackReq = new AcknowledgePanicAlertRequest(
                AcknowledgeNotes: "Notified by lab at 10:15 UTC. Patient started on Calcium gluconate 10% IV and Insulin-Dextrose infusion."
            );

            var ackRes = await doctorClient.PostAsJsonAsync($"/api/lab/specimens/{specimenId}/acknowledge-panic", ackReq);
            ackRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var ackReport = await ackRes.Content.ReadFromJsonAsync<LabVerificationResponse>();
            ackReport.Should().NotBeNull();
            ackReport!.PanicAcknowledgedAt.Should().NotBeNull();
            ackReport.PanicAcknowledgeNotes.Should().Contain("Calcium gluconate");
        }
    }
}

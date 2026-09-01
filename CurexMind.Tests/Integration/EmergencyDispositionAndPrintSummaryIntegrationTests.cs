using CurexMind.API.Contracts.Emergency;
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
    public class EmergencyDispositionAndPrintSummaryIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public EmergencyDispositionAndPrintSummaryIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanExecuteDisposition_AndGeneratePrintableSummary()
        {
            // Arrange
            var docClient = _factory.CreateDoctorClient();
            var visitId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var visit = new EmergencyVisit
                {
                    Id = visitId,
                    EmergencyAccessionNumber = $"EMG-{DateTime.UtcNow:yyyyMM}-55001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    ArrivalTime = DateTime.UtcNow.AddHours(-2),
                    ChiefComplaint = "Acute Appendicitis with localized RLQ peritonitis",
                    ArrivalMode = "Walk-In",
                    AssignedBayName = "Acute Bay 1",
                    BayType = EmergencyBayType.AcuteBed,
                    Status = EmergencyVisitStatus.InTreatment,
                    CurrentEsiLevel = EsiTriageLevel.Level2_Emergent
                };
                db.EmergencyVisits.Add(visit);

                var triage = new EmergencyTriageAssessment
                {
                    Id = Guid.NewGuid(),
                    EmergencyVisitId = visitId,
                    AssessedAt = DateTime.UtcNow.AddHours(-2),
                    EsiLevel = EsiTriageLevel.Level2_Emergent,
                    TemperatureCelsius = 38.6,
                    HeartRateBpm = 108,
                    BloodPressureSystolic = 125,
                    BloodPressureDiastolic = 80,
                    PainScore0to10 = 8,
                    TriageNotes = "Severe RLQ tenderness with positive McBurney point sign."
                };
                db.EmergencyTriageAssessments.Add(triage);

                await db.SaveChangesAsync();
            }

            // 1. Execute Emergency OR Transfer Disposition
            var dispReq = new ExecuteDispositionRequest(
                DispositionType: EmergencyDispositionType.TransferToEmergencyOR,
                AssignedInpatientWardBed: null,
                DispositionNotes: "Emergency laparoscopic appendectomy indicated. Surgical team consulted and prepared OR-1."
            );

            var dispRes = await docClient.PostAsJsonAsync($"/api/emergency/visits/{visitId}/disposition", dispReq);
            dispRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var visitDto = await dispRes.Content.ReadFromJsonAsync<EmergencyVisitResponse>();
            visitDto.Should().NotBeNull();
            visitDto!.Status.Should().Be(EmergencyVisitStatus.TransferredToOR);
            visitDto.DispositionType.Should().Be(EmergencyDispositionType.TransferToEmergencyOR);

            // 2. Generate Printable Emergency Summary
            var printRes = await docClient.GetAsync($"/api/emergency/visits/{visitId}/summary/print");
            printRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var printDto = await printRes.Content.ReadFromJsonAsync<EmergencyPrintableSummaryResponse>();
            printDto.Should().NotBeNull();
            printDto!.EmergencyAccessionNumber.Should().Be($"EMG-{DateTime.UtcNow:yyyyMM}-55001");
            printDto.PrintableHtmlSummary.Should().Contain("Emergency Department & Trauma Center");
            printDto.PrintableHtmlSummary.Should().Contain("Acute Appendicitis");
            printDto.PrintableHtmlSummary.Should().Contain("TransferToEmergencyOR");
        }
    }
}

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
    public class EmergencyCodeActivationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public EmergencyCodeActivationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task EmergencyTeam_CanActivateCodeBlue_AndDocumentCprFlowSheet()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();
            var visitId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var visit = new EmergencyVisit
                {
                    Id = visitId,
                    EmergencyAccessionNumber = $"EMG-{DateTime.UtcNow:yyyyMM}-66001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    ChiefComplaint = "Sudden collapse in ED waiting area. Unresponsive, pulseless.",
                    ArrivalMode = "Walk-In",
                    AssignedBayName = "Triage Bay",
                    BayType = EmergencyBayType.TriageArea,
                    Status = EmergencyVisitStatus.Arrived
                };
                db.EmergencyVisits.Add(visit);
                await db.SaveChangesAsync();
            }

            // Act: Activate Code Blue with CPR cycles, Defib shocks, and Epinephrine
            var codeReq = new ActivateEmergencyCodeRequest(
                CodeType: EmergencyCodeType.CodeBlue_CardiacArrest,
                ResuscitationLeaderDoctorId: CustomWebApplicationFactory.DoctorId,
                CprCyclesCount: 3,
                DefibrillationShocksCount: 2,
                EpinephrineDosesCount: 2,
                AchievedRosc: true,
                RoscTime: DateTime.UtcNow,
                OutcomeNotes: "VFib converted to sinus tachycardia after second 200J shock and 2mg Epinephrine. ROSC confirmed with palpable femoral pulse and arterial line waveform."
            );

            var res = await nurseClient.PostAsJsonAsync($"/api/emergency/visits/{visitId}/code-activations", codeReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var codeDto = await res.Content.ReadFromJsonAsync<EmergencyCodeActivationResponse>();
            codeDto.Should().NotBeNull();
            codeDto!.CodeType.Should().Be(EmergencyCodeType.CodeBlue_CardiacArrest);
            codeDto.AchievedRosc.Should().BeTrue();
            codeDto.DefibrillationShocksCount.Should().Be(2);

            // Verify visit escalated to ESI Level 1 and moved to Resuscitation Suite
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var updatedVisit = await db.EmergencyVisits.FindAsync(visitId);
                updatedVisit!.CurrentEsiLevel.Should().Be(EsiTriageLevel.Level1_Resuscitation);
                updatedVisit.BayType.Should().Be(EmergencyBayType.Resuscitation);
            }
        }
    }
}

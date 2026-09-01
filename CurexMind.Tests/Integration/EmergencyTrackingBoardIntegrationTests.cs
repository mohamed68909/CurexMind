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
    public class EmergencyTrackingBoardIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public EmergencyTrackingBoardIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndNurse_CanQueryRealTimeEmergencyTrackingBoard()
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
                    EmergencyAccessionNumber = $"EMG-{DateTime.UtcNow:yyyyMM}-88001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    ArrivalTime = DateTime.UtcNow.AddMinutes(-45),
                    ChiefComplaint = "Acute crushing retrosternal chest pain radiating to left arm",
                    ArrivalMode = "Ambulance",
                    AssignedBayName = "Resus Suite 2",
                    BayType = EmergencyBayType.Resuscitation,
                    Status = EmergencyVisitStatus.InTreatment,
                    CurrentEsiLevel = EsiTriageLevel.Level2_Emergent
                };
                db.EmergencyVisits.Add(visit);
                await db.SaveChangesAsync();
            }

            // Act: Query tracking board
            var res = await docClient.GetAsync("/api/emergency/tracking-board?status=InTreatment");

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var board = await res.Content.ReadFromJsonAsync<List<EmergencyVisitResponse>>();
            board.Should().NotBeNull();
            board!.Should().Contain(v => v.Id == visitId && v.AssignedBayName == "Resus Suite 2");
            var item = board.First(v => v.Id == visitId);
            item.CurrentEsiLevel.Should().Be(EsiTriageLevel.Level2_Emergent);
            item.ElapsedMinutesInED.Should().BeGreaterThanOrEqualTo(40);
        }
    }
}

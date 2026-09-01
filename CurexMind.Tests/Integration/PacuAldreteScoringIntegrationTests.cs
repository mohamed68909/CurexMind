using CurexMind.API.Contracts.Surgery;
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
    public class PacuAldreteScoringIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PacuAldreteScoringIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Nurse_CanRecordPacuRecovery_WithAldreteScoringAndDischargeCriteria()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();
            var surgeryId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var booking = new SurgeryBooking
                {
                    Id = surgeryId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    RoomId = CustomWebApplicationFactory.OrTheaterRoomId,
                    LeadSurgeonId = CustomWebApplicationFactory.DoctorId,
                    ScheduledStartTime = DateTime.UtcNow.AddDays(1),
                    ScheduledEndTime = DateTime.UtcNow.AddDays(1).AddHours(2),
                    ProcedureName = "Laparoscopic Cholecystectomy",
                    Status = SurgeryStatus.InPACU
                };
                db.SurgeryBookings.Add(booking);
                await db.SaveChangesAsync();
            }

            var pacuReq = new CreatePacuRecordRequest(
                ActivityScore: 2,       // Moves 4 extremities
                RespirationScore: 2,    // Breathes deeply & coughs
                CirculationScore: 2,    // BP within 20% of pre-op
                ConsciousnessScore: 2,  // Fully awake
                O2SaturationScore: 2,   // SpO2 > 92% on room air
                DischargeDestination: PacuDestination.Ward,
                NurseNotes: "Patient fully awake, pain controlled 2/10, stable for ward transfer."
            );

            // Act: Record PACU Aldrete recovery
            var res = await nurseClient.PostAsJsonAsync($"/api/surgeries/{surgeryId}/pacu", pacuReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var pacu = await res.Content.ReadFromJsonAsync<PacuRecordResponse>();
            pacu.Should().NotBeNull();
            pacu!.TotalAldreteScore.Should().Be(10);
            pacu.IsDischargeCriteriaMet.Should().BeTrue();
            pacu.DischargeDestination.Should().Be(PacuDestination.Ward);
        }
    }
}

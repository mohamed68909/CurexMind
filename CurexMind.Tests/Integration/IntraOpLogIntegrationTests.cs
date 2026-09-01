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
    public class IntraOpLogIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public IntraOpLogIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Nurse_CanRecordIntraOpSurgicalLog_WithBloodLossAndFluidTracking()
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
                    ProcedureName = "Laparoscopic Appendectomy",
                    Status = SurgeryStatus.InTheater
                };
                db.SurgeryBookings.Add(booking);
                await db.SaveChangesAsync();
            }

            var intraOpReq = new CreateIntraOpLogRequest(
                IncisionTime: DateTime.UtcNow.AddMinutes(-45),
                ClosureTime: DateTime.UtcNow,
                EstimatedBloodLossMl: 50,
                UrineOutputMl: 150,
                FluidsAdministeredMl: 1000,
                SurgicalFindings: "Suppurative, inflamed appendix located in retrocecal position without perforation.",
                Complications: "None. Uneventful procedure.",
                ScrubNurseId: null,
                CirculatingNurseId: null
            );

            // Act: Record intra-op log
            var res = await nurseClient.PostAsJsonAsync($"/api/surgeries/{surgeryId}/intra-op", intraOpReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var log = await res.Content.ReadFromJsonAsync<IntraOpLogResponse>();
            log.Should().NotBeNull();
            log!.EstimatedBloodLossMl.Should().Be(50);
            log.SurgicalFindings.Should().Contain("retrocecal position");
        }
    }
}

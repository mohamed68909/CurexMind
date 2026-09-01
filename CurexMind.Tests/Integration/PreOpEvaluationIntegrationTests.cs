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
    public class PreOpEvaluationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PreOpEvaluationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanRecordPreOpEvaluation_AndClearPatientForSurgery()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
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
                    ProcedureName = "Inguinal Hernia Repair",
                    Status = SurgeryStatus.Scheduled
                };
                db.SurgeryBookings.Add(booking);
                await db.SaveChangesAsync();
            }

            var preOpReq = new CreatePreOpEvaluationRequest(
                AsaScore: AsaScore.ASA_II,
                MallampatiScore: MallampatiScore.Class_I,
                NpoStatusHours: 8,
                AirwayNotes: "Normal thyromental distance, full neck range of motion",
                AnesthesiaPlan: AnesthesiaType.General,
                CardiacPulmonaryRisk: "Controlled mild hypertension, low cardiac risk",
                IsClearedForSurgery: true,
                PreOpNotes: "Patient consented, pre-op lab work reviewed and within normal limits."
            );

            // Act: Record pre-op assessment
            var res = await doctorClient.PostAsJsonAsync($"/api/surgeries/{surgeryId}/pre-op", preOpReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var eval = await res.Content.ReadFromJsonAsync<PreOpEvaluationResponse>();
            eval.Should().NotBeNull();
            eval!.AsaScore.Should().Be(AsaScore.ASA_II);
            eval.IsClearedForSurgery.Should().BeTrue();

            // Verify booking state updated to PreOpChecked
            var bookRes = await doctorClient.GetAsync($"/api/surgeries/bookings/{surgeryId}");
            bookRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var bookingDto = await bookRes.Content.ReadFromJsonAsync<SurgeryBookingResponse>();
            bookingDto.Should().NotBeNull();
            bookingDto!.Status.Should().Be(SurgeryStatus.PreOpChecked);
        }
    }
}

using CurexMind.API.Contracts.Surgery;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class OrBookingIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public OrBookingIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanBookSurgery_AndConflictDetectionPreventsDoubleBooking()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientA = CustomWebApplicationFactory.PatientAPatientId;
            var patientB = CustomWebApplicationFactory.PatientBPatientId;
            var roomId = CustomWebApplicationFactory.OrTheaterRoomId;
            var surgeonId = CustomWebApplicationFactory.DoctorId;

            var startTime = DateTime.UtcNow.AddDays(2).Date.AddHours(9);
            var endTime = startTime.AddHours(2);

            var bookReq1 = new BookSurgeryRequest(
                PatientId: patientA,
                RoomId: roomId,
                LeadSurgeonId: surgeonId,
                AnesthesiologistId: null,
                ScheduledStartTime: startTime,
                ScheduledEndTime: endTime,
                ProcedureName: "Laparoscopic Cholecystectomy",
                SurgeryType: SurgeryType.Elective
            );

            // Act 1: First booking succeeds
            var res1 = await doctorClient.PostAsJsonAsync("/api/surgeries/bookings", bookReq1);
            res1.StatusCode.Should().Be(HttpStatusCode.Created);
            var booking = await res1.Content.ReadFromJsonAsync<SurgeryBookingResponse>();
            booking.Should().NotBeNull();
            booking!.Status.Should().Be(SurgeryStatus.Scheduled);

            // Act 2: Overlapping booking for same room should be rejected with 400
            var bookReq2 = new BookSurgeryRequest(
                PatientId: patientB,
                RoomId: roomId,
                LeadSurgeonId: surgeonId,
                AnesthesiologistId: null,
                ScheduledStartTime: startTime.AddMinutes(30), // Overlaps
                ScheduledEndTime: endTime.AddMinutes(30),
                ProcedureName: "Open Appendectomy",
                SurgeryType: SurgeryType.Emergency
            );

            var res2 = await doctorClient.PostAsJsonAsync("/api/surgeries/bookings", bookReq2);
            res2.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            // Act 3: Query OR Theater schedule
            var schedRes = await doctorClient.GetAsync($"/api/surgeries/theaters/schedule?date={startTime:yyyy-MM-dd}&roomId={roomId}");
            schedRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var schedules = await schedRes.Content.ReadFromJsonAsync<List<OrTheaterScheduleResponse>>();
            schedules.Should().NotBeNull();
            schedules!.Should().Contain(s => s.RoomId == roomId && s.ScheduledSurgeries.Count >= 1);
        }
    }
}

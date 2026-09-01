using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class DoctorScheduleIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DoctorScheduleIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanConfigureSchedule_AndGenerateAvailableSlots()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var doctorId = CustomWebApplicationFactory.DoctorId;
            var clinicId = CustomWebApplicationFactory.CardiologyClinicId;

            var createScheduleReq = new CreateDoctorScheduleRequest(
                DoctorId: doctorId,
                ClinicId: clinicId,
                DayOfWeek: DayOfWeek.Monday,
                StartTime: new TimeOnly(9, 0),
                EndTime: new TimeOnly(12, 0),
                SlotDurationMinutes: 30,
                MaxPatientsPerDay: 6,
                Notes: "Monday morning cardiology clinic"
            );

            // Act 1: Create Schedule
            var scheduleRes = await doctorClient.PostAsJsonAsync("/api/doctor-schedules", createScheduleReq);
            scheduleRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await scheduleRes.Content.ReadFromJsonAsync<DoctorScheduleResponse>();
            created.Should().NotBeNull();
            created!.DoctorId.Should().Be(doctorId);
            created.SlotDurationMinutes.Should().Be(30);

            // Act 2: Query Available Slots for a Monday
            var targetMonday = new DateOnly(2026, 9, 7); // Monday
            var slotsRes = await doctorClient.GetAsync($"/api/doctor-schedules/available-slots?doctorId={doctorId}&clinicId={clinicId}&date={targetMonday:yyyy-MM-dd}");
            slotsRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var slots = await slotsRes.Content.ReadFromJsonAsync<List<AvailableSlotResponse>>();
            slots.Should().NotBeNull();
            slots!.Should().HaveCount(6); // 9:00, 9:30, 10:00, 10:30, 11:00, 11:30

            // Act 3: Apply Leave for Doctor on that Monday
            var leaveReq = new CreateDoctorLeaveRequest(
                StartDate: targetMonday.ToDateTime(TimeOnly.MinValue),
                EndDate: targetMonday.ToDateTime(TimeOnly.MaxValue),
                Reason: "Attending cardiology conference"
            );

            var leaveRes = await doctorClient.PostAsJsonAsync($"/api/doctor-schedules/doctor/{doctorId}/leaves", leaveReq);
            leaveRes.StatusCode.Should().Be(HttpStatusCode.OK);

            // Act 4: Query Available Slots again - should return 0 slots due to approved leave
            var blockedSlotsRes = await doctorClient.GetAsync($"/api/doctor-schedules/available-slots?doctorId={doctorId}&clinicId={clinicId}&date={targetMonday:yyyy-MM-dd}");
            blockedSlotsRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var blockedSlots = await blockedSlotsRes.Content.ReadFromJsonAsync<List<AvailableSlotResponse>>();
            blockedSlots.Should().BeEmpty();
        }
    }
}

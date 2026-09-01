using CurexMind.API.Contracts.Appinments.Requests;
using CurexMind.API.Contracts.Appinments.Respones;
using CurexMind.API.Contracts.Appointments.Responses;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class NoShowHandlingIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public NoShowHandlingIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Receptionist_CanMarkAppointmentAsNoShow()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();
            var receptionistClient = _factory.CreateReceptionistClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var doctorId = CustomWebApplicationFactory.DoctorId;
            var clinicId = CustomWebApplicationFactory.CardiologyClinicId;

            // 1. Create an appointment via admin
            var createAptReq = new CreateAppointmentDto
            {
                PatientId = patientId,
                DoctorId = doctorId,
                ClinicId = clinicId,
                Date = DateTime.UtcNow.AddDays(1).Date,
                Time = new TimeSpan(10, 0, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.Consultation,
                Status = AppointmentStatus.Confirmed,
                Notes = "Follow-up consultation"
            };

            var aptRes = await adminClient.PostAsJsonAsync("/api/Appointments", createAptReq);
            aptRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdApt = await aptRes.Content.ReadFromJsonAsync<ResponserAppointmentDto>();
            createdApt.Should().NotBeNull();

            // 2. Mark appointment as No-Show via receptionist
            var noShowRes = await receptionistClient.PostAsync($"/api/receptionist/appointments/{createdApt!.AppointmentId}/no-show?reason=PatientDidNotArrive", null);

            // Assert
            noShowRes.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // Fetch appointment to verify status
            var getAptRes = await adminClient.GetAsync($"/api/Appointments/{createdApt.AppointmentId}");
            getAptRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updatedApt = await getAptRes.Content.ReadFromJsonAsync<AppointmentDetailsResponse>();
            updatedApt!.Status.Should().Be(AppointmentStatus.NoShow.ToString());
        }
    }
}

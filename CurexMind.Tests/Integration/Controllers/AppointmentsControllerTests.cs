using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using Xunit;

namespace CurexMind.Tests.Integration.Controllers
{
    public class AppointmentsControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public AppointmentsControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetAllAppointments_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync("/api/Appointments");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetAllAppointments_WhenCallerIsPatient_ReturnsForbidden()
        {
            // Arrange: Patients are not authorized for global GetAllAppointments
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.GetAsync("/api/Appointments");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetAllAppointments_WhenAdmin_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.GetAsync("/api/Appointments");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetMyAppointments_WhenPatientAuthenticated_ReturnsOk()
        {
            // Arrange: Seed an appointment for Patient A
            var clinicId = Guid.NewGuid();
            var doctorId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var clinic = new Clinic { Id = clinicId, Name = "Appt Clinic", Description = "Desc", Location = "Loc" };
                var doctor = new Doctor { Id = doctorId, ClinicId = clinicId, Clinic = clinic, FullName = "Dr. Appt", Specialization = "GP" };
                var appointment = new Appointment
                {
                    Id = Guid.NewGuid(),
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = doctorId,
                    ClinicId = clinicId,
                    AppointmentDate = DateTime.UtcNow.AddDays(10).Date,
                    AppointmentTime = new TimeSpan(9, 0, 0),
                    Duration = 30,
                    Type = AppointmentType.Follow_Up,
                    Status = AppointmentStatus.Waiting,
                    IsDeleted = false
                };

                db.Clinics.Add(clinic);
                db.Doctors.Add(doctor);
                db.Appointments.Add(appointment);
                await db.SaveChangesAsync();
            }

            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.GetAsync($"/api/Appointments/patient/{CustomWebApplicationFactory.PatientAPatientId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}

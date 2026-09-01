using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using Xunit;

namespace CurexMind.Tests.Security
{
    public class AppointmentBolaTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public AppointmentBolaTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task CancelAppointment_WhenCallerIsNotOwnerPatient_ReturnsForbidden()
        {
            // Arrange: Create a clinic, doctor, and an appointment belonging to Patient A
            var clinicId = Guid.NewGuid();
            var doctorId = Guid.NewGuid();
            var appointmentId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var clinic = new Clinic
                {
                    Id = clinicId,
                    Name = "Cardiology Test Clinic",
                    Description = "Test Clinic Description",
                    Location = "Building A, Floor 2",
                    IsActive = true
                };
                db.Clinics.Add(clinic);

                var doctor = new Doctor
                {
                    Id = doctorId,
                    ClinicId = clinicId,
                    FullName = "Dr. Test Doctor",
                    Specialization = "Cardiology",
                    UserId = Guid.NewGuid().ToString(),
                    IsDeleted = false
                };
                db.Doctors.Add(doctor);

                var appointment = new Appointment
                {
                    Id = appointmentId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId, // Belongs to Patient A
                    DoctorId = doctorId,
                    ClinicId = clinicId,
                    AppointmentDate = DateTime.UtcNow.AddDays(2).Date,
                    AppointmentTime = new TimeSpan(10, 0, 0),
                    Duration = 30,
                    Type = AppointmentType.Initial_Exam,
                    Status = AppointmentStatus.Waiting,
                    IsDeleted = false
                };
                db.Appointments.Add(appointment);
                await db.SaveChangesAsync();
            }

            // Act: Patient B attempts to delete/cancel Patient A's appointment
            var clientPatientB = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientBPatientId,
                userId: CustomWebApplicationFactory.PatientBUserId,
                email: "patientb@test.curexmind.local");

            var response = await clientPatientB.DeleteAsync($"/api/Appointments/{appointmentId}");

            // Assert: Patient B must be Forbidden (HTTP 403)
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden, "Patients must not be allowed to cancel appointments owned by another patient.");
        }

        [Fact]
        public async Task CancelAppointment_WhenCallerIsOwnerPatient_IsAllowed()
        {
            // Arrange: Create a clinic, doctor, and an appointment belonging to Patient A
            var clinicId = Guid.NewGuid();
            var doctorId = Guid.NewGuid();
            var appointmentId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var clinic = new Clinic
                {
                    Id = clinicId,
                    Name = "Pediatrics Test Clinic",
                    Description = "Pediatrics Department Description",
                    Location = "Building B, Floor 1",
                    IsActive = true
                };
                db.Clinics.Add(clinic);

                var doctor = new Doctor
                {
                    Id = doctorId,
                    ClinicId = clinicId,
                    FullName = "Dr. Test Doctor 2",
                    Specialization = "Pediatrics",
                    UserId = Guid.NewGuid().ToString(),
                    IsDeleted = false
                };
                db.Doctors.Add(doctor);

                var appointment = new Appointment
                {
                    Id = appointmentId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId, // Belongs to Patient A
                    DoctorId = doctorId,
                    ClinicId = clinicId,
                    AppointmentDate = DateTime.UtcNow.AddDays(3).Date,
                    AppointmentTime = new TimeSpan(14, 0, 0),
                    Duration = 30,
                    Type = AppointmentType.First_Visit,
                    Status = AppointmentStatus.Waiting,
                    IsDeleted = false
                };
                db.Appointments.Add(appointment);
                await db.SaveChangesAsync();
            }

            // Act: Patient A cancels their own appointment
            var clientPatientA = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            var response = await clientPatientA.DeleteAsync($"/api/Appointments/{appointmentId}");

            // Assert: Patient A is authorized to cancel their own appointment (HTTP 204 NoContent)
            response.StatusCode.Should().Be(HttpStatusCode.NoContent, "Owner patient is authorized to cancel their own appointment.");
        }
    }
}

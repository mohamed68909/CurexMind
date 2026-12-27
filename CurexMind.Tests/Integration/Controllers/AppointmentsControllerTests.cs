using CurexMind.API.Contracts.Appinments.Requests;
using CurexMind.API.Contracts.Appinments.Respones;
using CurexMind.API.Contracts.Appointments.Responses;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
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

        [Fact]
        public async Task GetAppointmentById_ReturnsEnrichedFields_AndReceptionistCanAccess()
        {
            // Arrange
            var appointmentId = Guid.NewGuid();
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Appointments.Add(new Appointment
                {
                    Id = appointmentId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    AppointmentDate = DateTime.UtcNow.AddDays(12).Date,
                    AppointmentTime = new TimeSpan(11, 30, 0),
                    Duration = 30,
                    Type = AppointmentType.First_Visit,
                    Status = AppointmentStatus.Confirmed,
                    PaymentStatus = PaymentStatus.Success,
                    Notes = "Enriched details test",
                    IsDeleted = false
                });
                await db.SaveChangesAsync();
            }

            var receptionistClient = _factory.CreateReceptionistClient();

            // Act
            var response = await receptionistClient.GetAsync($"/api/Appointments/{appointmentId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var details = await response.Content.ReadFromJsonAsync<AppointmentDetailsResponse>();
            details.Should().NotBeNull();
            details!.DoctorId.Should().Be(CustomWebApplicationFactory.DoctorDoctorId);
            details.ClinicId.Should().Be(CustomWebApplicationFactory.TestClinicId);
            details.AppointmentType.Should().Be(AppointmentType.First_Visit.ToString());
            details.Price.Should().Be(500m);
            details.ReferenceCode.Should().StartWith("APT-");
            details.ReferenceCode.Should().HaveLength(12);
        }

        [Fact]
        public async Task GetMyAppointments_ReturnsDoctorId_AndIsPaidReflectsPaymentStatusSuccess()
        {
            // Arrange: Seed 2 appointments — (1) Completed but PaymentStatus=Pending -> IsPaid=false, (2) Waiting with PaymentStatus=Success -> IsPaid=true
            var completedUnpaidId = Guid.NewGuid();
            var waitingPaidId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Appointments.AddRange(
                    new Appointment
                    {
                        Id = completedUnpaidId,
                        PatientId = CustomWebApplicationFactory.PatientBPatientId,
                        DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                        ClinicId = CustomWebApplicationFactory.TestClinicId,
                        AppointmentDate = DateTime.UtcNow.AddDays(15).Date,
                        AppointmentTime = new TimeSpan(9, 0, 0),
                        Duration = 30,
                        Type = AppointmentType.Follow_Up,
                        Status = AppointmentStatus.Completed,
                        PaymentStatus = PaymentStatus.Pending,
                        IsDeleted = false
                    },
                    new Appointment
                    {
                        Id = waitingPaidId,
                        PatientId = CustomWebApplicationFactory.PatientBPatientId,
                        DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                        ClinicId = CustomWebApplicationFactory.TestClinicId,
                        AppointmentDate = DateTime.UtcNow.AddDays(16).Date,
                        AppointmentTime = new TimeSpan(10, 0, 0),
                        Duration = 30,
                        Type = AppointmentType.Initial_Exam,
                        Status = AppointmentStatus.Waiting,
                        PaymentStatus = PaymentStatus.Success,
                        IsDeleted = false
                    });
                await db.SaveChangesAsync();
            }

            var patientBClient = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientBPatientId,
                userId: CustomWebApplicationFactory.PatientBUserId,
                email: "patientb@test.curexmind.local");

            // Act
            var response = await patientBClient.GetAsync($"/api/Appointments/patient/{CustomWebApplicationFactory.PatientBPatientId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var list = await response.Content.ReadFromJsonAsync<List<MyAppointmentResponse>>();
            list.Should().NotBeNull();

            var unpaidItem = list!.First(a => a.AppointmentId == completedUnpaidId);
            unpaidItem.DoctorId.Should().Be(CustomWebApplicationFactory.DoctorDoctorId);
            unpaidItem.IsPaid.Should().BeFalse();

            var paidItem = list!.First(a => a.AppointmentId == waitingPaidId);
            paidItem.DoctorId.Should().Be(CustomWebApplicationFactory.DoctorDoctorId);
            paidItem.IsPaid.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateAppointment_EnforcesRouteAppointmentIdOverBody_AndAllowsReceptionist()
        {
            // Arrange
            var appointmentId = Guid.NewGuid();
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Appointments.Add(new Appointment
                {
                    Id = appointmentId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    AppointmentDate = DateTime.UtcNow.AddDays(20).Date,
                    AppointmentTime = new TimeSpan(13, 0, 0),
                    Duration = 30,
                    Type = AppointmentType.First_Visit,
                    Status = AppointmentStatus.Waiting,
                    Notes = "Original note",
                    IsDeleted = false
                });
                await db.SaveChangesAsync();
            }

            var receptionistClient = _factory.CreateReceptionistClient();
            var updateBody = new UpdateAppointmentDto
            {
                AppointmentId = Guid.NewGuid(), // Mismatched body ID must be overridden by route appointmentId
                PatientId = CustomWebApplicationFactory.PatientAPatientId,
                DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                ClinicId = CustomWebApplicationFactory.TestClinicId,
                Date = DateTime.UtcNow.AddDays(21).Date,
                Time = new TimeSpan(15, 0, 0),
                DurationMinutes = 45,
                AppointmentType = AppointmentType.Follow_Up,
                Status = AppointmentStatus.Confirmed,
                Notes = "Updated by receptionist"
            };

            // Act
            var response = await receptionistClient.PutAsJsonAsync($"/api/Appointments/{appointmentId}", updateBody);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var updated = await db.Appointments.AsNoTracking().FirstAsync(a => a.Id == appointmentId);
                updated.Notes.Should().Be("Updated by receptionist");
                updated.Status.Should().Be(AppointmentStatus.Confirmed);
                updated.Duration.Should().Be(45);
            }
        }
    }
}

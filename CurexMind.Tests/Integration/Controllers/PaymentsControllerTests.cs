using CurexMind.API.Contracts.Payment.Requests;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration.Controllers
{
    public class PaymentsControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PaymentsControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetAllPayments_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync("/api/Payments");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetAllPayments_WhenPatient_ReturnsForbidden()
        {
            // Arrange
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.GetAsync("/api/Payments");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetAllPayments_WhenAdmin_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.GetAsync("/api/Payments");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task CreatePayment_WhenUserIsNotOwnerAndNotAdmin_ReturnsForbidden()
        {
            // Arrange: Seed an appointment for Patient A
            var appointmentId = Guid.NewGuid();
            var clinicId = Guid.NewGuid();
            var doctorId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var clinic = new Clinic { Id = clinicId, Name = "Payment Clinic", Description = "Desc", Location = "Loc" };
                var doctor = new Doctor { Id = doctorId, ClinicId = clinicId, Clinic = clinic, FullName = "Dr. Pay", Specialization = "GP" };
                var appointment = new Appointment
                {
                    Id = appointmentId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId, // Patient A
                    DoctorId = doctorId,
                    ClinicId = clinicId,
                    AppointmentDate = DateTime.UtcNow.AddDays(7).Date,
                    AppointmentTime = new TimeSpan(10, 0, 0),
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

            // Act: Patient B attempts to create payment for Patient A's appointment
            var clientPatientB = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientBPatientId,
                userId: CustomWebApplicationFactory.PatientBUserId,
                email: "patientb@test.curexmind.local");

            var request = new CreatePaymentRequest { Amount = 150, Method = PaymentMethod.Card };
            var response = await clientPatientB.PostAsJsonAsync($"/api/Payments/{appointmentId}", request);

            // Assert: Access Denied -> Forbidden
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}

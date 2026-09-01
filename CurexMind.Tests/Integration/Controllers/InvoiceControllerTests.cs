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
    public class InvoiceControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public InvoiceControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetAllInvoices_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync("/api/invoices");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetAllInvoices_WhenCallerIsPatient_ReturnsForbidden()
        {
            // Arrange
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.GetAsync("/api/invoices");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetAllInvoices_WhenAdmin_ReturnsOk()
        {
            // Arrange: Seed an invoice first so GetAll doesn't return 404
            var invoiceId = Guid.NewGuid();
            var clinicId = Guid.NewGuid();
            var doctorId = Guid.NewGuid();
            var serviceTypeId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var clinic = new Clinic { Id = clinicId, Name = "Invoice Clinic", Description = "Desc", Location = "Loc" };
                var doctor = new Doctor { Id = doctorId, ClinicId = clinicId, Clinic = clinic, FullName = "Dr. Invoice", Specialization = "GP" };
                var serviceType = new ServiceType { Id = serviceTypeId, Name = "Consultation" };

                var invoice = new Invoice
                {
                    Id = invoiceId,
                    InvoiceNumber = "INV-TEST-001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = doctorId,
                    Doctor = doctor,
                    ClinicId = clinicId,
                    ServiceTypeId = serviceTypeId,
                    ServiceType = serviceType,
                    TotalAmountEGP = 200,
                    FinalAmountEGP = 200,
                    PaymentMethod = "Card",
                    Status = InvoiceStatus.Paid,
                    IsDeleted = false
                };

                db.Clinics.Add(clinic);
                db.Doctors.Add(doctor);
                db.ServiceTypes.Add(serviceType);
                db.Invoices.Add(invoice);
                await db.SaveChangesAsync();
            }

            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.GetAsync("/api/invoices");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ExportPdf_WhenPatientAccessesOtherPatientInvoice_ReturnsForbidden()
        {
            // Arrange: Seed an invoice belonging to Patient A
            var invoiceId = Guid.NewGuid();
            var clinicId = Guid.NewGuid();
            var doctorId = Guid.NewGuid();
            var serviceTypeId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var clinic = new Clinic { Id = clinicId, Name = "Pdf Clinic", Description = "Desc", Location = "Loc" };
                var doctorUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. PDF" };
                var doctor = new Doctor { Id = doctorId, UserId = doctorUser.Id, User = doctorUser, ClinicId = clinicId, Clinic = clinic, FullName = "Dr. PDF", Specialization = "GP" };
                var serviceType = new ServiceType { Id = serviceTypeId, Name = "Consultation" };

                var invoice = new Invoice
                {
                    Id = invoiceId,
                    InvoiceNumber = "INV-PDF-001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId, // Patient A
                    DoctorId = doctorId,
                    Doctor = doctor,
                    ClinicId = clinicId,
                    ServiceTypeId = serviceTypeId,
                    ServiceType = serviceType,
                    TotalAmountEGP = 300,
                    FinalAmountEGP = 300,
                    PaymentMethod = "Card",
                    Status = InvoiceStatus.Paid,
                    IsDeleted = false
                };

                db.Clinics.Add(clinic);
                db.Users.Add(doctorUser);
                db.Doctors.Add(doctor);
                db.ServiceTypes.Add(serviceType);
                db.Invoices.Add(invoice);
                await db.SaveChangesAsync();
            }

            // Act: Patient B attempts to export PDF for Patient A's invoice (BOLA)
            var clientPatientB = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientBPatientId,
                userId: CustomWebApplicationFactory.PatientBUserId,
                email: "patientb@test.curexmind.local");

            var response = await clientPatientB.GetAsync($"/api/invoices/{invoiceId}/pdf");

            // Assert: Patient B must be Forbidden
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}

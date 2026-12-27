using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Invoice.Requests;
using CurexMind.API.Contracts.Invoice.Responses;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using CurexMind.Tests.Helpers;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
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

        [Fact]
        public async Task GetPatientInvoices_WhenUnauthenticated_ReturnsUnauthorized()
        {
            var client = _factory.CreateAnonymousClient();
            var response = await client.GetAsync($"/api/Invoices/patient/{CustomWebApplicationFactory.PatientAPatientId}");
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetPatientInvoices_WhenPatientAccessesOwnInvoices_ReturnsOk()
        {
            var invoiceId = Guid.NewGuid();
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Invoices.Add(new Invoice
                {
                    Id = invoiceId,
                    InvoiceNumber = "INV-OWN-001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    ServiceTypeId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    TotalAmountEGP = 250,
                    FinalAmountEGP = 250,
                    PaymentMethod = "Cash",
                    Status = InvoiceStatus.Paid,
                    InvoiceDate = DateTime.UtcNow,
                    VisitDate = DateTime.UtcNow,
                    VisitTime = new TimeOnly(11, 0),
                    IsDeleted = false
                });
                await db.SaveChangesAsync();
            }

            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            var response = await client.GetAsync($"/api/Invoices/patient/{CustomWebApplicationFactory.PatientAPatientId}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var list = await response.Content.ReadFromJsonAsync<List<InvoiceSummaryDto>>();
            list.Should().NotBeNull();
            list!.Should().Contain(i => i.InvoiceId == invoiceId);
        }

        [Fact]
        public async Task GetPatientInvoices_WhenPatientAccessesOtherPatientInvoices_ReturnsForbidden()
        {
            var clientPatientB = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientBPatientId,
                userId: CustomWebApplicationFactory.PatientBUserId,
                email: "patientb@test.curexmind.local");

            var response = await clientPatientB.GetAsync($"/api/Invoices/patient/{CustomWebApplicationFactory.PatientAPatientId}");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetPatientInvoices_WhenReceptionistAccessesPatientInvoices_ReturnsOk()
        {
            var client = _factory.CreateReceptionistClient();

            var response = await client.GetAsync($"/api/Invoices/patient/{CustomWebApplicationFactory.PatientAPatientId}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetPatientInvoices_WhenPatientNotFound_ReturnsNotFound()
        {
            var client = _factory.CreateAdminClient();

            var response = await client.GetAsync($"/api/Invoices/patient/{Guid.NewGuid()}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task ExportPdf_WhenPatientHasNullPatientIdClaim_ReturnsForbidden()
        {
            // Arrange: Seed an invoice belonging to Patient A
            var invoiceId = Guid.NewGuid();
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Invoices.Add(new Invoice
                {
                    Id = invoiceId,
                    InvoiceNumber = "INV-NULL-CLAIM-001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    ServiceTypeId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    TotalAmountEGP = 400,
                    FinalAmountEGP = 400,
                    PaymentMethod = "Cash",
                    Status = InvoiceStatus.Paid,
                    InvoiceDate = DateTime.UtcNow,
                    VisitDate = DateTime.UtcNow,
                    VisitTime = new TimeOnly(12, 0),
                    IsDeleted = false
                });
                await db.SaveChangesAsync();
            }

            // Act: Patient token WITHOUT a patientId claim attempts to download PDF (null-claim IDOR)
            var client = _factory.CreateClient();
            var tokenWithoutPatientId = TestJwtTokenFactory.GenerateToken(
                userId: Guid.NewGuid().ToString(),
                email: "noclaim@test.curexmind.local",
                roles: new[] { DefaultRoles.Patient.Name },
                patientId: null);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenWithoutPatientId);

            var response = await client.GetAsync($"/api/invoices/{invoiceId}/pdf");

            // Assert: Must fail closed with 403 Forbidden
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetInvoiceDetails_ReturnsEnrichedFields_AndUpdatePersistsServiceTypeVisitDateAndNotes()
        {
            // Arrange: Seed an unpaid invoice
            var invoiceId = Guid.NewGuid();
            var initialServiceTypeId = Guid.Parse("44444444-4444-4444-4444-444444444444"); // Consultation
            var updatedServiceTypeId = Guid.Parse("66666666-6666-6666-6666-666666666666"); // Lab Test
            var dueDate = DateTime.UtcNow.Date.AddDays(14);
            var initialVisitDate = DateTime.UtcNow.Date.AddDays(-1);
            var updatedVisitDate = DateTime.UtcNow.Date;

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Invoices.Add(new Invoice
                {
                    Id = invoiceId,
                    InvoiceNumber = "INV-ENRICH-001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    ServiceTypeId = initialServiceTypeId,
                    TotalAmountEGP = 500,
                    DiscountEGP = 50,
                    FinalAmountEGP = 450,
                    PaidAmountEGP = 0,
                    PaymentMethod = "Card",
                    Status = InvoiceStatus.Due,
                    InvoiceDate = DateTime.UtcNow,
                    VisitDate = initialVisitDate,
                    VisitTime = new TimeOnly(10, 30),
                    DueDate = dueDate,
                    Notes = "Initial notes",
                    IsDeleted = false
                });
                await db.SaveChangesAsync();
            }

            var receptionistClient = _factory.CreateReceptionistClient();

            // Act 1: Fetch details and verify enriched fields
            var getRes = await receptionistClient.GetAsync($"/api/invoices/{invoiceId}");
            getRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var details = await getRes.Content.ReadFromJsonAsync<InvoiceDetailsDto>();
            details.Should().NotBeNull();
            details!.InvoiceNumber.Should().Be("INV-ENRICH-001");
            details.ServiceTypeId.Should().Be(initialServiceTypeId);
            details.ServiceTypeName.Should().Be("Consultation");
            details.VisitDate.Date.Should().Be(initialVisitDate);
            details.DueDate!.Value.Date.Should().Be(dueDate);
            details.PaymentMethod.Should().Be("Card");

            // Act 2: Update ServiceTypeId, VisitDate, and Notes via Receptionist
            var updateDto = new UpdateInvoiceDto
            {
                PatientId = CustomWebApplicationFactory.PatientAPatientId,
                DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                ServiceDetails = new ServiceDetailsDto
                {
                    ServiceTypeId = updatedServiceTypeId,
                    VisitDate = updatedVisitDate,
                    ClinicName = "Test Main Clinic"
                },
                AmountDetails = new AmountDetailsDto
                {
                    TotalAmountEGP = 600,
                    DiscountEGP = 0,
                    FinalAmountEGP = 600
                },
                PaymentInformation = new PaymentInformationDto
                {
                    PaymentMethod = "Cash",
                    PaymentStatus = "Partial",
                    AmountPaidEGP = 200
                },
                Notes = "Updated lab test notes"
            };

            var putRes = await receptionistClient.PutAsJsonAsync($"/api/invoices/{invoiceId}", updateDto);
            putRes.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // Assert: Persisted updates are returned on subsequent GET
            var getAfterRes = await receptionistClient.GetAsync($"/api/invoices/{invoiceId}");
            getAfterRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updatedDetails = await getAfterRes.Content.ReadFromJsonAsync<InvoiceDetailsDto>();
            updatedDetails!.ServiceTypeId.Should().Be(updatedServiceTypeId);
            updatedDetails.ServiceTypeName.Should().Be("Lab Test");
            updatedDetails.VisitDate.Date.Should().Be(updatedVisitDate);
            updatedDetails.Notes.Should().Be("Updated lab test notes");
            updatedDetails.PaymentMethod.Should().Be("Cash");
        }

        [Fact]
        public async Task GetAllInvoices_WhenAccountantOrReceptionist_ReturnsOk()
        {
            var accountantClient = _factory.CreateAccountantClient();
            var receptionistClient = _factory.CreateReceptionistClient();

            (await accountantClient.GetAsync("/api/invoices")).StatusCode.Should().Be(HttpStatusCode.OK);
            (await receptionistClient.GetAsync("/api/invoices")).StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}

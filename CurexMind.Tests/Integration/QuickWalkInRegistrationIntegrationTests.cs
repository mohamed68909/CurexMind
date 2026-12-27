using CurexMind.API.Contracts.ReceptionistWorkflow;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Helpers;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class QuickWalkInRegistrationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public QuickWalkInRegistrationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Receptionist_CanQuickRegisterWalkInPatient_AndGenerateQueueTokenSlip()
        {
            // Arrange
            var receptionistClient = _factory.CreateReceptionistClient();
            var clinicId = CustomWebApplicationFactory.CardiologyClinicId;
            var doctorId = CustomWebApplicationFactory.DoctorId;

            var walkInReq = new QuickWalkInPatientRequest(
                FullName: "Walkin Test Patient",
                PhoneNumber: "01099887766",
                Gender: Gender.Male,
                DateOfBirth: new DateTime(1990, 5, 20),
                NationalId: "29005201234567",
                BloodType: BloodType.O_Positive,
                TargetClinicId: clinicId,
                TargetDoctorId: doctorId,
                ReasonForVisit: "Acute headache and high blood pressure"
            );

            // Act
            var res = await receptionistClient.PostAsJsonAsync("/api/receptionist/patients/quick-register", walkInReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var walkInRes = await res.Content.ReadFromJsonAsync<QuickWalkInResponse>();
            walkInRes.Should().NotBeNull();
            walkInRes!.MedicalRecordNumber.Should().StartWith("MRN-");
            walkInRes.QueueToken.Should().NotBeNull();
            walkInRes.QueueToken!.TokenNumber.Should().NotBeNullOrEmpty();
            walkInRes.QueueToken.PrintableSlip.Should().Contain("CUREXMIND MEDICAL CENTER");
            walkInRes.QueueToken.PrintableSlip.Should().Contain("Walkin Test Patient");
            walkInRes.ConsultationInvoiceId.Should().NotBeNull();

            // Verify BE-002: Generated walk-in invoice has a valid ServiceTypeId FK referencing an actual ServiceType
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var invoice = await db.Invoices
                .Include(i => i.ServiceType)
                .FirstOrDefaultAsync(i => i.Id == walkInRes.ConsultationInvoiceId!.Value);

            invoice.Should().NotBeNull();
            invoice!.ServiceTypeId.Should().NotBe(Guid.Empty);
            invoice.ServiceType.Should().NotBeNull();
            invoice.ServiceType.Name.Should().Be("Consultation");
            invoice.PaymentMethod.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task GetServiceTypes_ContainsMedicalClinicServiceTypes_AndNoHvacEntries()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();

            // Act
            var response = await adminClient.GetAsync("/api/invoices/service-types");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var serviceTypes = await response.Content.ReadFromJsonAsync<List<ServiceTypeDto>>();
            serviceTypes.Should().NotBeNull();

            var names = serviceTypes!.Select(s => s.Name).ToList();
            names.Should().Contain(new[] { "Consultation", "Follow-up", "Lab Test", "X-Ray", "Surgery", "Emergency" });
            names.Should().NotContain("Installation");
            names.Should().NotContain("Maintenance");
            names.Should().NotContain("Emergency Repair");
        }

        [Fact]
        public async Task DbSeeder_EnsureCoreDataAsync_RenamesLegacyHvacServiceTypesInPlace()
        {
            // Arrange: Simulate an existing database with legacy HVAC names on the seeded GUIDs
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var installId = Guid.Parse("55555555-5555-5555-5555-555555555555");
            var maintId = Guid.Parse("66666666-6666-6666-6666-666666666666");
            var emergId = Guid.Parse("77777777-7777-7777-7777-777777777777");

            db.ServiceTypes.AddRange(
                new ServiceType { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Consultation" },
                new ServiceType { Id = installId, Name = "Installation" },
                new ServiceType { Id = maintId, Name = "Maintenance" },
                new ServiceType { Id = emergId, Name = "Emergency Repair" }
            );
            await db.SaveChangesAsync();

            // Act
            await DbSeeder.EnsureCoreDataAsync(db);

            // Assert
            var allTypes = await db.ServiceTypes.AsNoTracking().ToListAsync();
            allTypes.First(s => s.Id == installId).Name.Should().Be("Follow-up");
            allTypes.First(s => s.Id == maintId).Name.Should().Be("Lab Test");
            allTypes.First(s => s.Id == emergId).Name.Should().Be("Emergency");
            allTypes.Select(s => s.Name).Should().Contain(new[] { "Consultation", "Follow-up", "Lab Test", "X-Ray", "Surgery", "Emergency" });
            allTypes.Select(s => s.Name).Should().NotContain(new[] { "Installation", "Maintenance", "Emergency Repair" });
        }
    }
}

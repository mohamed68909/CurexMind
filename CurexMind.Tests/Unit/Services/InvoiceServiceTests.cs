using CurexMind.API.Contracts.Invoice.Requests;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class InvoiceServiceTests
    {
        [Fact]
        public async Task CreateInvoiceAsync_WhenPatientNotFound_ReturnsInvalidPatientError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new InvoiceService(db);
            var req = new CreateInvoiceDto
            {
                PatientId = Guid.NewGuid(),
                DoctorId = Guid.NewGuid(),
                ServiceDetails = new ServiceDetailsDto { ServiceTypeId = Guid.NewGuid(), VisitDate = DateTime.UtcNow, ClinicName = "Clinic" },
                AmountDetails = new AmountDetailsDto { TotalAmountEGP = 100, DiscountEGP = 0, FinalAmountEGP = 100 },
                PaymentInformation = new PaymentInformationDto { PaymentMethod = "Card", PaymentStatus = "Due", AmountPaidEGP = 0 },
                Notes = "Notes"
            };

            // Act
            var result = await service.CreateInvoiceAsync(req);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(InvoiceErrors.InvalidPatient.Code);
        }

        [Fact]
        public async Task CreateInvoiceAsync_WhenDoctorNotFound_ReturnsInvalidDoctorError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), NationalId = "12345678901234", Address = "A1" };
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var service = new InvoiceService(db);
            var req = new CreateInvoiceDto
            {
                PatientId = patient.PatientId,
                DoctorId = Guid.NewGuid(),
                ServiceDetails = new ServiceDetailsDto { ServiceTypeId = Guid.NewGuid(), VisitDate = DateTime.UtcNow, ClinicName = "Clinic" },
                AmountDetails = new AmountDetailsDto { TotalAmountEGP = 100, DiscountEGP = 0, FinalAmountEGP = 100 },
                PaymentInformation = new PaymentInformationDto { PaymentMethod = "Card", PaymentStatus = "Due", AmountPaidEGP = 0 },
                Notes = "Notes"
            };

            // Act
            var result = await service.CreateInvoiceAsync(req);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(InvoiceErrors.InvalidDoctor.Code);
        }

        [Fact]
        public async Task CreateInvoiceAsync_WhenAmountIsNegative_ReturnsInvalidAmountError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Clinic A", Description = "Desc", Location = "Loc" };
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Patient A" };
            var patient = new Patient { PatientId = Guid.NewGuid(), UserId = user.Id, User = user, NationalId = "12345678901234", Address = "A1" };
            var doctorUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. Doc" };
            var doctor = new Doctor { Id = Guid.NewGuid(), UserId = doctorUser.Id, User = doctorUser, ClinicId = clinic.Id, Clinic = clinic, FullName = "Dr. Doc", Specialization = "GP" };
            
            db.Clinics.Add(clinic);
            db.Users.AddRange(user, doctorUser);
            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();

            var service = new InvoiceService(db);
            var req = new CreateInvoiceDto
            {
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                ServiceDetails = new ServiceDetailsDto { ServiceTypeId = Guid.NewGuid(), VisitDate = DateTime.UtcNow, ClinicName = "Clinic" },
                AmountDetails = new AmountDetailsDto { TotalAmountEGP = -100, DiscountEGP = 0, FinalAmountEGP = -100 },
                PaymentInformation = new PaymentInformationDto { PaymentMethod = "Card", PaymentStatus = "Due", AmountPaidEGP = 0 },
                Notes = "Notes"
            };

            // Act
            var result = await service.CreateInvoiceAsync(req);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(InvoiceErrors.InvalidAmount.Code);
        }

        [Fact]
        public async Task CreateInvoiceAsync_WhenValid_CreatesInvoiceSuccessfully()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Clinic A", Description = "Desc", Location = "Loc" };
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "John Patient" };
            var patient = new Patient { PatientId = Guid.NewGuid(), UserId = user.Id, User = user, NationalId = "12345678901234", Address = "A1" };
            var doctorUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. Doc" };
            var doctor = new Doctor { Id = Guid.NewGuid(), UserId = doctorUser.Id, User = doctorUser, ClinicId = clinic.Id, Clinic = clinic, FullName = "Dr. Doc", Specialization = "GP" };

            db.Clinics.Add(clinic);
            db.Users.AddRange(user, doctorUser);
            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();

            var service = new InvoiceService(db);
            var req = new CreateInvoiceDto
            {
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                ServiceDetails = new ServiceDetailsDto { ServiceTypeId = Guid.NewGuid(), VisitDate = DateTime.UtcNow, ClinicName = "Clinic A" },
                AmountDetails = new AmountDetailsDto { TotalAmountEGP = 500, DiscountEGP = 50, FinalAmountEGP = 450 },
                PaymentInformation = new PaymentInformationDto { PaymentMethod = "Card", PaymentStatus = "Due", AmountPaidEGP = 0 },
                Notes = "Consultation invoice"
            };

            // Act
            var result = await service.CreateInvoiceAsync(req);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.InvoiceId.Should().NotBeEmpty();
            result.Value.AmountBreakdown.Total.Should().Be(450);
        }

        [Fact]
        public async Task DeleteInvoiceAsync_WhenNotFound_ReturnsNotFoundError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new InvoiceService(db);

            // Act
            var result = await service.DeleteInvoiceAsync(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(InvoiceErrors.NotFound.Code);
        }

        [Fact]
        public async Task DeleteInvoiceAsync_WhenFound_SetsIsDeletedTrue()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                InvoiceNumber = "INV-001",
                IsDeleted = false
            };
            db.Invoices.Add(invoice);
            await db.SaveChangesAsync();

            var service = new InvoiceService(db);

            // Act
            var result = await service.DeleteInvoiceAsync(invoice.Id);

            // Assert
            result.IsSuccess.Should().BeTrue();
            var deleted = await db.Invoices.FindAsync(invoice.Id);
            deleted!.IsDeleted.Should().BeTrue();
        }

        [Fact]
        public async Task GeneratePdfExportAsync_WhenPatientMismatch_ReturnsAccessDeniedError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Clinic A", Description = "Desc", Location = "Loc" };
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Patient A" };
            var patient = new Patient { PatientId = Guid.NewGuid(), UserId = user.Id, User = user, NationalId = "12345678901234", Address = "A1" };
            var doctorUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. Doc" };
            var doctor = new Doctor { Id = Guid.NewGuid(), UserId = doctorUser.Id, User = doctorUser, ClinicId = clinic.Id, Clinic = clinic, FullName = "Dr. Doc", Specialization = "GP" };
            var serviceType = new ServiceType { Id = Guid.NewGuid(), Name = "General Consultation" };

            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                InvoiceNumber = "INV-100",
                PatientId = patient.PatientId,
                Patient = patient,
                DoctorId = doctor.Id,
                Doctor = doctor,
                ServiceTypeId = serviceType.Id,
                ServiceType = serviceType,
                TotalAmountEGP = 100,
                FinalAmountEGP = 100,
                PaymentMethod = "Card",
                Status = InvoiceStatus.Paid,
                IsDeleted = false
            };

            db.Clinics.Add(clinic);
            db.Users.AddRange(user, doctorUser);
            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            db.ServiceTypes.Add(serviceType);
            db.Invoices.Add(invoice);
            await db.SaveChangesAsync();

            var service = new InvoiceService(db);

            // Act: Patient B attempts to generate PDF for Patient A's invoice
            var patientBId = Guid.NewGuid();
            var result = await service.GeneratePdfExportAsync(invoice.Id, patientId: patientBId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.AccessDenied.Code);
        }

        [Fact]
        public async Task GeneratePdfExportAsync_WhenEnforceOwnershipTrueAndPatientIdNull_FailsClosedWithAccessDenied()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Clinic B", Description = "Desc", Location = "Loc" };
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Patient A" };
            var patient = new Patient { PatientId = Guid.NewGuid(), UserId = user.Id, User = user, NationalId = "12345678901234", Address = "A1" };
            var doctorUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. Doc" };
            var doctor = new Doctor { Id = Guid.NewGuid(), UserId = doctorUser.Id, User = doctorUser, ClinicId = clinic.Id, Clinic = clinic, FullName = "Dr. Doc", Specialization = "GP" };
            var serviceType = new ServiceType { Id = Guid.NewGuid(), Name = "Consultation" };

            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                InvoiceNumber = "INV-FAILCLOSED-001",
                PatientId = patient.PatientId,
                Patient = patient,
                DoctorId = doctor.Id,
                Doctor = doctor,
                ServiceTypeId = serviceType.Id,
                ServiceType = serviceType,
                TotalAmountEGP = 150,
                FinalAmountEGP = 150,
                PaymentMethod = "Cash",
                Status = InvoiceStatus.Paid,
                IsDeleted = false
            };

            db.Clinics.Add(clinic);
            db.Users.AddRange(user, doctorUser);
            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            db.ServiceTypes.Add(serviceType);
            db.Invoices.Add(invoice);
            await db.SaveChangesAsync();

            var service = new InvoiceService(db);

            // Act: Calling with enforceOwnership=true (default) and patientId=null MUST fail closed
            var result = await service.GeneratePdfExportAsync(invoice.Id, patientId: null, enforceOwnership: true);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.AccessDenied.Code);
        }
    }
}

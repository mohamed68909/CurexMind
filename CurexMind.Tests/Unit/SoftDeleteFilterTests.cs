using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CurexMind.Tests.Unit
{
    public class SoftDeleteFilterTests
    {
        [Fact]
        public async Task SoftDeleteFilter_OnAppointment_ExcludesDeletedRecordsFromNormalQueries()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patientId = Guid.NewGuid();
            var doctorId = Guid.NewGuid();
            var clinicId = Guid.NewGuid();

            var activeAppt = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                DoctorId = doctorId,
                ClinicId = clinicId,
                AppointmentDate = DateTime.UtcNow.Date,
                AppointmentTime = new TimeSpan(9, 0, 0),
                Duration = 30,
                Type = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting,
                IsDeleted = false
            };

            var deletedAppt = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                DoctorId = doctorId,
                ClinicId = clinicId,
                AppointmentDate = DateTime.UtcNow.Date,
                AppointmentTime = new TimeSpan(11, 0, 0),
                Duration = 30,
                Type = AppointmentType.First_Visit,
                Status = AppointmentStatus.Cancel,
                IsDeleted = false
            };

            db.Appointments.AddRange(activeAppt, deletedAppt);
            await db.SaveChangesAsync();

            // Soft-delete the second appointment
            deletedAppt.IsDeleted = true;
            await db.SaveChangesAsync();

            // Act: Normal query
            var normalList = await db.Appointments.ToListAsync();

            // Act: Admin query with IgnoreQueryFilters
            var allList = await db.Appointments.IgnoreQueryFilters().ToListAsync();

            // Assert
            normalList.Should().HaveCount(1);
            normalList.First().Id.Should().Be(activeAppt.Id);

            allList.Should().HaveCount(2);
        }

        [Fact]
        public async Task SoftDeleteFilter_OnInvoice_ExcludesDeletedRecordsFromNormalQueries()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patientId = Guid.NewGuid();

            var activeInvoice = new Invoice
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                InvoiceNumber = "INV-ACTIVE-001",
                TotalAmountEGP = 500,
                PaidAmountEGP = 500,
                Status = InvoiceStatus.Paid,
                IsDeleted = false
            };

            var deletedInvoice = new Invoice
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                InvoiceNumber = "INV-DELETED-002",
                TotalAmountEGP = 300,
                PaidAmountEGP = 0,
                Status = InvoiceStatus.Due,
                IsDeleted = false
            };

            db.Invoices.AddRange(activeInvoice, deletedInvoice);
            await db.SaveChangesAsync();

            // Soft-delete the second invoice
            deletedInvoice.IsDeleted = true;
            await db.SaveChangesAsync();

            // Act
            var normalList = await db.Invoices.ToListAsync();
            var allList = await db.Invoices.IgnoreQueryFilters().ToListAsync();

            // Assert
            normalList.Should().HaveCount(1);
            normalList.First().Id.Should().Be(activeInvoice.Id);

            allList.Should().HaveCount(2);
        }
    }
}

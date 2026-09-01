using CurexMind.API.Contracts.Payment.Requests;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class PaymentServiceTests
    {
        private readonly Mock<ILogger<PaymentService>> _mockLogger;

        public PaymentServiceTests()
        {
            _mockLogger = new Mock<ILogger<PaymentService>>();
        }

        [Fact]
        public async Task CreateAsync_WhenAppointmentNotFound_ReturnsNotFoundError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new PaymentService(db, _mockLogger.Object);
            var req = new CreatePaymentRequest { Amount = 100, Method = PaymentMethod.Card };

            // Act
            var result = await service.CreateAsync("user-1", Guid.NewGuid(), req);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(PaymentErrors.NotFound.Code);
        }

        [Fact]
        public async Task CreateAsync_WhenUserNotOwnerAndNotAdmin_ReturnsAccessDenied()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), UserId = "owner-user", Address = "A" };
            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                Patient = patient
            };
            db.Patients.Add(patient);
            db.Appointments.Add(appointment);
            await db.SaveChangesAsync();

            var service = new PaymentService(db, _mockLogger.Object);
            var req = new CreatePaymentRequest { Amount = 100, Method = PaymentMethod.Card };

            // Act: "attacker-user" tries to create payment for "owner-user"'s appointment
            var result = await service.CreateAsync("attacker-user", appointment.Id, req, isAdmin: false);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.AccessDenied.Code);
        }

        [Fact]
        public async Task CreateAsync_WhenWalletPayment_SetsSuccessAndConfirmsAppointment()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), UserId = "user-1", Address = "A" };
            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                Patient = patient,
                Status = AppointmentStatus.Waiting
            };
            db.Patients.Add(patient);
            db.Appointments.Add(appointment);
            await db.SaveChangesAsync();

            var service = new PaymentService(db, _mockLogger.Object);
            var req = new CreatePaymentRequest { Amount = 250, Method = PaymentMethod.Wallet };

            // Act
            var result = await service.CreateAsync("user-1", appointment.Id, req);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Status.Should().Be(PaymentStatus.Success);
            result.Value.ConfirmedAt.Should().NotBeNull();

            var updatedAppointment = await db.Appointments.FindAsync(appointment.Id);
            updatedAppointment!.Status.Should().Be(AppointmentStatus.Confirmed);
            updatedAppointment.PaymentStatus.Should().Be(PaymentStatus.Success);
        }

        [Fact]
        public async Task CancelPaymentAsync_WhenAlreadySuccess_ReturnsAlreadyPaidError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), UserId = "user-1", Address = "A" };
            var appointment = new Appointment { Id = Guid.NewGuid(), PatientId = patient.PatientId, Patient = patient };
            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                Patient = patient,
                AppointmentId = appointment.Id,
                Appointment = appointment,
                Status = PaymentStatus.Success,
                Amount = 100
            };
            db.Patients.Add(patient);
            db.Appointments.Add(appointment);
            db.Payments.Add(payment);
            await db.SaveChangesAsync();

            var service = new PaymentService(db, _mockLogger.Object);

            // Act
            var result = await service.CancelPaymentAsync(payment.Id, "user-1");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(PaymentErrors.AlreadyPaid.Code);
        }

        [Fact]
        public async Task CancelPaymentAsync_WhenPending_CancelsPayment()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), UserId = "user-1", Address = "A" };
            var appointment = new Appointment { Id = Guid.NewGuid(), PatientId = patient.PatientId, Patient = patient };
            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                Patient = patient,
                AppointmentId = appointment.Id,
                Appointment = appointment,
                Status = PaymentStatus.Pending,
                Amount = 100
            };
            db.Patients.Add(patient);
            db.Appointments.Add(appointment);
            db.Payments.Add(payment);
            await db.SaveChangesAsync();

            var service = new PaymentService(db, _mockLogger.Object);

            // Act
            var result = await service.CancelPaymentAsync(payment.Id, "user-1");

            // Assert
            result.IsSuccess.Should().BeTrue();
            var updated = await db.Payments.FindAsync(payment.Id);
            updated!.Status.Should().Be(PaymentStatus.Cancelled);
        }
    }
}

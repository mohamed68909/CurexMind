using CurexMind.API.Contracts.Appinments.Requests;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class AppointmentServiceTests
    {
        [Fact]
        public async Task CreateAppointmentAsync_WhenPatientDoesNotExist_ReturnsInvalidPatientError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new AppointmentService(db);
            var request = new CreateAppointmentDto
            {
                PatientId = Guid.NewGuid(),
                DoctorId = Guid.NewGuid(),
                ClinicId = Guid.NewGuid(),
                Date = DateTime.UtcNow.AddDays(2),
                Time = new TimeSpan(10, 0, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting,
                Notes = "Notes"
            };

            // Act
            var result = await service.CreateAppointmentAsync(request, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(AppointmentErrors.InvalidPatient.Code);
        }

        [Fact]
        public async Task CreateAppointmentAsync_WhenDoctorDoesNotExist_ReturnsInvalidDoctorError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), NationalId = "11111111111111", Address = "Street" };
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var service = new AppointmentService(db);
            var request = new CreateAppointmentDto
            {
                PatientId = patient.PatientId,
                DoctorId = Guid.NewGuid(),
                ClinicId = Guid.NewGuid(),
                Date = DateTime.UtcNow.AddDays(2),
                Time = new TimeSpan(10, 0, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting,
                Notes = "Notes"
            };

            // Act
            var result = await service.CreateAppointmentAsync(request, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(AppointmentErrors.InvalidDoctor.Code);
        }

        [Fact]
        public async Task CreateAppointmentAsync_WhenDateIsInThePast_ReturnsInvalidDateError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Clinic A", Description = "Desc", Location = "Loc" };
            var patient = new Patient { PatientId = Guid.NewGuid(), NationalId = "11111111111111", Address = "Street" };
            var doctor = new Doctor { Id = Guid.NewGuid(), ClinicId = clinic.Id, Clinic = clinic, FullName = "Dr. Doc", Specialization = "GP" };

            db.Clinics.Add(clinic);
            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();

            var service = new AppointmentService(db);
            var request = new CreateAppointmentDto
            {
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                ClinicId = clinic.Id,
                Date = DateTime.UtcNow.AddDays(-2),
                Time = new TimeSpan(10, 0, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting,
                Notes = "Notes"
            };

            // Act
            var result = await service.CreateAppointmentAsync(request, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(AppointmentErrors.InvalidDate.Code);
        }

        [Fact]
        public async Task CreateAppointmentAsync_WhenSlotAlreadyBooked_ReturnsAlreadyExistsError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Clinic A", Description = "Desc", Location = "Loc" };
            var patient = new Patient { PatientId = Guid.NewGuid(), NationalId = "11111111111111", Address = "Street" };
            var doctor = new Doctor { Id = Guid.NewGuid(), ClinicId = clinic.Id, Clinic = clinic, FullName = "Dr. Doc", Specialization = "GP" };
            var date = DateTime.UtcNow.AddDays(3).Date;
            var time = new TimeSpan(11, 0, 0);

            db.Clinics.Add(clinic);
            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            db.Appointments.Add(new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                AppointmentDate = date,
                AppointmentTime = time,
                IsDeleted = false
            });
            await db.SaveChangesAsync();

            var service = new AppointmentService(db);
            var request = new CreateAppointmentDto
            {
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                ClinicId = clinic.Id,
                Date = date,
                Time = time,
                DurationMinutes = 30,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting,
                Notes = "Notes"
            };

            // Act
            var result = await service.CreateAppointmentAsync(request, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(AppointmentErrors.AlreadyExists.Code);
        }

        [Fact]
        public async Task CreateAppointmentAsync_WhenValid_CreatesAppointmentSuccessfully()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Clinic A", Description = "Desc", Location = "Loc" };
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Alice Doe" };
            var patient = new Patient { PatientId = Guid.NewGuid(), UserId = user.Id, NationalId = "11111111111111", Address = "Street" };
            var doctor = new Doctor { Id = Guid.NewGuid(), ClinicId = clinic.Id, Clinic = clinic, FullName = "Dr. Smith", Specialization = "Cardiology" };

            db.Clinics.Add(clinic);
            db.Users.Add(user);
            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();

            var service = new AppointmentService(db);
            var request = new CreateAppointmentDto
            {
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                ClinicId = clinic.Id,
                Date = DateTime.UtcNow.AddDays(5).Date,
                Time = new TimeSpan(14, 30, 0),
                DurationMinutes = 45,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting,
                Notes = "Initial consultation"
            };

            // Act
            var result = await service.CreateAppointmentAsync(request, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.AppointmentId.Should().NotBeEmpty();
            result.Value.DoctorName.Should().Be("Dr. Smith");
            result.Value.PatientName.Should().Be("Alice Doe");
        }

        [Fact]
        public async Task GetAppointmentsByIdAsync_WhenNotFound_ReturnsNotFoundError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new AppointmentService(db);

            // Act
            var result = await service.GetAppointmentsByIdAsync(Guid.NewGuid(), CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(AppointmentErrors.NotFound.Code);
        }

        [Fact]
        public async Task DeleteAppointmentAsync_WhenExists_MarksAsDeletedAndCancelled()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                Status = AppointmentStatus.Waiting,
                IsDeleted = false
            };
            db.Appointments.Add(appointment);
            await db.SaveChangesAsync();

            var service = new AppointmentService(db);

            // Act
            var result = await service.DeleteAppointmentAsync(appointment.Id, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            var updated = await db.Appointments.FindAsync(appointment.Id);
            updated!.IsDeleted.Should().BeTrue();
            updated.Status.Should().Be(AppointmentStatus.Cancel);
        }
    }
}

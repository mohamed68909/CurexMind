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

        [Fact]
        public async Task CreateAppointmentAsync_WhenSequentialConflictingRequests_RejectsSecondRequest()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Cardio Clinic", Description = "Desc", Location = "Loc" };
            var user1 = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Patient One" };
            var user2 = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Patient Two" };
            var patient1 = new Patient { PatientId = Guid.NewGuid(), UserId = user1.Id, NationalId = "11111111111111", Address = "Street 1" };
            var patient2 = new Patient { PatientId = Guid.NewGuid(), UserId = user2.Id, NationalId = "22222222222222", Address = "Street 2" };
            var doctor = new Doctor { Id = Guid.NewGuid(), ClinicId = clinic.Id, Clinic = clinic, FullName = "Dr. Adams", Specialization = "Cardiology" };

            db.Clinics.Add(clinic);
            db.Users.AddRange(user1, user2);
            db.Patients.AddRange(patient1, patient2);
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();

            var service = new AppointmentService(db);
            var date = DateTime.UtcNow.AddDays(7).Date;
            var time = new TimeSpan(10, 0, 0);

            var request1 = new CreateAppointmentDto
            {
                PatientId = patient1.PatientId,
                DoctorId = doctor.Id,
                ClinicId = clinic.Id,
                Date = date,
                Time = time,
                DurationMinutes = 30,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting
            };

            var request2 = new CreateAppointmentDto
            {
                PatientId = patient2.PatientId,
                DoctorId = doctor.Id,
                ClinicId = clinic.Id,
                Date = date,
                Time = time,
                DurationMinutes = 30,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting
            };

            // Act
            var res1 = await service.CreateAppointmentAsync(request1, CancellationToken.None);
            var res2 = await service.CreateAppointmentAsync(request2, CancellationToken.None);

            // Assert: Exactly one succeeds, second gets AlreadyExists conflict error
            res1.IsSuccess.Should().BeTrue();
            res2.IsSuccess.Should().BeFalse();
            res2.Error.Code.Should().Be(AppointmentErrors.AlreadyExists.Code);
        }
    }
}

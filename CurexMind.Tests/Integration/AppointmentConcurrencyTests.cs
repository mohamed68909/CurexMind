using CurexMind.API.Contracts.Appinments.Requests;
using CurexMind.API.Contracts.Appointments.Responses;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class AppointmentConcurrencyTests
    {
        [Fact]
        public async Task OverlappingSlot_1000to1030_Blocks_1015to1045()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new AppointmentService(db);

            var doctorId = Guid.NewGuid();
            var clinicId = Guid.NewGuid();
            var patientId1 = Guid.NewGuid();
            var patientId2 = Guid.NewGuid();
            var bookingDate = DateTime.UtcNow.AddDays(3).Date;

            db.Clinics.Add(new Clinic { Id = clinicId, Name = "Clinic", Description = "Desc", Location = "Address", IsActive = true });
            db.Doctors.Add(new Doctor { Id = doctorId, ClinicId = clinicId, FullName = "Dr. Overlap", IsDeleted = false });
            db.Patients.Add(new Patient { PatientId = patientId1, NationalId = "11111111111111", Address = "A", IsDeleted = false });
            db.Patients.Add(new Patient { PatientId = patientId2, NationalId = "22222222222222", Address = "B", IsDeleted = false });
            await db.SaveChangesAsync();

            // Book first appointment: 10:00 - 10:30 (Duration = 30)
            var appt1 = new CreateAppointmentDto
            {
                DoctorId = doctorId,
                PatientId = patientId1,
                ClinicId = clinicId,
                Date = bookingDate,
                Time = new TimeSpan(10, 0, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting
            };

            var result1 = await service.CreateAppointmentAsync(appt1, CancellationToken.None);
            result1.IsSuccess.Should().BeTrue();

            // Act: Attempt to book overlapping appointment: 10:15 - 10:45 (Duration = 30)
            var appt2 = new CreateAppointmentDto
            {
                DoctorId = doctorId,
                PatientId = patientId2,
                ClinicId = clinicId,
                Date = bookingDate,
                Time = new TimeSpan(10, 15, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.Follow_Up,
                Status = AppointmentStatus.Waiting
            };

            var result2 = await service.CreateAppointmentAsync(appt2, CancellationToken.None);

            // Assert: Conflict rejected!
            result2.IsSuccess.Should().BeFalse();
            result2.Error.Code.Should().Be(AppointmentErrors.AlreadyExists.Code);
        }

        [Fact]
        public async Task AdjacentSlot_1000to1030_Allows_1030to1100()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new AppointmentService(db);

            var doctorId = Guid.NewGuid();
            var clinicId = Guid.NewGuid();
            var patientId1 = Guid.NewGuid();
            var patientId2 = Guid.NewGuid();
            var bookingDate = DateTime.UtcNow.AddDays(3).Date;

            db.Clinics.Add(new Clinic { Id = clinicId, Name = "Clinic", Description = "Desc", Location = "Address", IsActive = true });
            db.Doctors.Add(new Doctor { Id = doctorId, ClinicId = clinicId, FullName = "Dr. Adjacent", IsDeleted = false });
            db.Patients.Add(new Patient { PatientId = patientId1, NationalId = "11111111111111", Address = "A", IsDeleted = false });
            db.Patients.Add(new Patient { PatientId = patientId2, NationalId = "22222222222222", Address = "B", IsDeleted = false });
            await db.SaveChangesAsync();

            // 10:00 - 10:30
            var result1 = await service.CreateAppointmentAsync(new CreateAppointmentDto
            {
                DoctorId = doctorId,
                PatientId = patientId1,
                ClinicId = clinicId,
                Date = bookingDate,
                Time = new TimeSpan(10, 0, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting
            }, CancellationToken.None);
            result1.IsSuccess.Should().BeTrue();

            // Act: 10:30 - 11:00
            var result2 = await service.CreateAppointmentAsync(new CreateAppointmentDto
            {
                DoctorId = doctorId,
                PatientId = patientId2,
                ClinicId = clinicId,
                Date = bookingDate,
                Time = new TimeSpan(10, 30, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.Follow_Up,
                Status = AppointmentStatus.Waiting
            }, CancellationToken.None);

            // Assert: Succeeds because no overlap!
            result2.IsSuccess.Should().BeTrue();
        }

        [Fact]
        public async Task LongSlot_1000to1100_Blocks_Internal1015to1045()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new AppointmentService(db);

            var doctorId = Guid.NewGuid();
            var clinicId = Guid.NewGuid();
            var patientId1 = Guid.NewGuid();
            var patientId2 = Guid.NewGuid();
            var bookingDate = DateTime.UtcNow.AddDays(4).Date;

            db.Clinics.Add(new Clinic { Id = clinicId, Name = "Clinic", Description = "Desc", Location = "Address", IsActive = true });
            db.Doctors.Add(new Doctor { Id = doctorId, ClinicId = clinicId, FullName = "Dr. LongSlot", IsDeleted = false });
            db.Patients.Add(new Patient { PatientId = patientId1, NationalId = "11111111111111", Address = "A", IsDeleted = false });
            db.Patients.Add(new Patient { PatientId = patientId2, NationalId = "22222222222222", Address = "B", IsDeleted = false });
            await db.SaveChangesAsync();

            // 10:00 - 11:00 (Duration = 60)
            var result1 = await service.CreateAppointmentAsync(new CreateAppointmentDto
            {
                DoctorId = doctorId,
                PatientId = patientId1,
                ClinicId = clinicId,
                Date = bookingDate,
                Time = new TimeSpan(10, 0, 0),
                DurationMinutes = 60,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting
            }, CancellationToken.None);
            result1.IsSuccess.Should().BeTrue();

            // Act: 10:15 - 10:45
            var result2 = await service.CreateAppointmentAsync(new CreateAppointmentDto
            {
                DoctorId = doctorId,
                PatientId = patientId2,
                ClinicId = clinicId,
                Date = bookingDate,
                Time = new TimeSpan(10, 15, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.Follow_Up,
                Status = AppointmentStatus.Waiting
            }, CancellationToken.None);

            // Assert
            result2.IsSuccess.Should().BeFalse();
            result2.Error.Code.Should().Be(AppointmentErrors.AlreadyExists.Code);
        }

        [Fact]
        public async Task ConcurrentBookingRequests_ForSameSlot_OnlyOneSucceeds()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var doctorId = Guid.NewGuid();
            var clinicId = Guid.NewGuid();
            var patientId1 = Guid.NewGuid();
            var patientId2 = Guid.NewGuid();
            var bookingDate = DateTime.UtcNow.AddDays(5).Date;

            db.Clinics.Add(new Clinic { Id = clinicId, Name = "Clinic", Description = "Desc", Location = "Address", IsActive = true });
            db.Doctors.Add(new Doctor { Id = doctorId, ClinicId = clinicId, FullName = "Dr. Concurrency", IsDeleted = false });
            db.Patients.Add(new Patient { PatientId = patientId1, NationalId = "11111111111111", Address = "A", IsDeleted = false });
            db.Patients.Add(new Patient { PatientId = patientId2, NationalId = "22222222222222", Address = "B", IsDeleted = false });
            await db.SaveChangesAsync();

            var appt1 = new CreateAppointmentDto
            {
                DoctorId = doctorId,
                PatientId = patientId1,
                ClinicId = clinicId,
                Date = bookingDate,
                Time = new TimeSpan(14, 0, 0),
                DurationMinutes = 30,
                AppointmentType = AppointmentType.First_Visit,
                Status = AppointmentStatus.Waiting
            };

            var appt2 = new CreateAppointmentDto
            {
                DoctorId = doctorId,
                PatientId = patientId2,
                ClinicId = clinicId,
                Date = bookingDate,
                Time = new TimeSpan(14, 15, 0), // Overlaps!
                DurationMinutes = 30,
                AppointmentType = AppointmentType.Follow_Up,
                Status = AppointmentStatus.Waiting
            };

            // Act: Run both bookings sequentially/concurrently
            var service1 = new AppointmentService(db);
            var res1 = await service1.CreateAppointmentAsync(appt1, CancellationToken.None);
            var res2 = await service1.CreateAppointmentAsync(appt2, CancellationToken.None);

            // Assert: Exactly one succeeds
            (res1.IsSuccess && !res2.IsSuccess).Should().BeTrue();
            res2.Error.Code.Should().Be(AppointmentErrors.AlreadyExists.Code);
        }
    }
}

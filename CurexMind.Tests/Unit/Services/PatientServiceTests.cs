using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services;
using CurexMind.API.Services.Interface;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class PatientServiceTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
        private readonly Mock<ILogger<PatientService>> _mockLogger;
        private readonly Mock<IImageFileService> _mockImageFileService;

        public PatientServiceTests()
        {
            var userStore = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);
            _mockLogger = new Mock<ILogger<PatientService>>();
            _mockImageFileService = new Mock<IImageFileService>();
        }

        [Fact]
        public async Task GetPatientByIdAsync_WhenPatientNotFound_ReturnsNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new PatientService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.GetPatientByIdAsync(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(PatientErrors.NotFound.Code);
        }

        [Fact]
        public async Task GetPatientByIdAsync_WhenPatientExists_ReturnsPatientDto()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = "John Doe",
                Email = "john@curexmind.local",
                PhoneNumber = "01000000001"
            };
            db.Users.Add(user);

            var patient = new Patient
            {
                PatientId = Guid.NewGuid(),
                UserId = user.Id,
                NationalId = "12345678901234",
                Gender = Gender.Male,
                Address = "123 Medical Way",
                DateOfBirth = new DateTime(1990, 1, 1),
                SocialStatus = SocialStatus.Married,
                IsDeleted = false
            };
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var service = new PatientService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.GetPatientByIdAsync(patient.PatientId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.FullName.Should().Be("John Doe");
            result.Value.NationalId.Should().Be("12345678901234");
            result.Value.Address.Should().Be("123 Medical Way");
        }

        [Fact]
        public async Task GetPatientsAsync_WhenCalled_ReturnsPagedPatients()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user1 = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Patient One", PhoneNumber = "01111111111" };
            var user2 = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Patient Two", PhoneNumber = "02222222222" };
            db.Users.AddRange(user1, user2);

            db.Patients.Add(new Patient { PatientId = Guid.NewGuid(), UserId = user1.Id, NationalId = "11111111111111", Address = "A1" });
            db.Patients.Add(new Patient { PatientId = Guid.NewGuid(), UserId = user2.Id, NationalId = "22222222222222", Address = "A2" });
            await db.SaveChangesAsync();

            var service = new PatientService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.GetPatientsAsync(search: null, page: 1, pageSize: 10);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Data.Should().HaveCount(2);
            result.Value.TotalCount.Should().Be(2);
        }

        [Fact]
        public async Task Delete_WhenPatientNotFound_ReturnsNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new PatientService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.Delete(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(PatientErrors.NotFound.Code);
        }

        [Fact]
        public async Task Delete_WhenPatientExists_SoftDeletesPatient()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient
            {
                PatientId = Guid.NewGuid(),
                NationalId = "99999999999999",
                Address = "Delete Address",
                IsDeleted = false
            };
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var service = new PatientService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.Delete(patient.PatientId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            var deleted = await db.Patients.FindAsync(patient.PatientId);
            deleted!.IsDeleted.Should().BeTrue();
            deleted.DeletedOn.Should().NotBeNull();
        }

        [Fact]
        public async Task GetAllInvoicesByPatientIdAsync_WhenPatientNotFound_ReturnsNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new PatientService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.GetAllInvoicesByPatientIdAsync(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(PatientErrors.NotFound.Code);
        }

        [Fact]
        public async Task GetAllAppointmentsByPatientIdAsync_WhenPatientNotFound_ReturnsNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new PatientService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.GetAllAppointmentsByPatientIdAsync(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(PatientErrors.NotFound.Code);
        }

        [Fact]
        public async Task GetAllStaysByPatientIdAsync_WhenPatientNotFound_ReturnsNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new PatientService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.GetAllStaysByPatientIdAsync(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(PatientErrors.NotFound.Code);
        }
    }
}

using CurexMind.API.Contracts.Review.Requests;
using CurexMind.API.Entities;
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
    public class DoctorServiceTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
        private readonly Mock<ILogger<DoctorService>> _mockLogger;
        private readonly Mock<IImageFileService> _mockImageFileService;

        public DoctorServiceTests()
        {
            var userStore = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);
            _mockLogger = new Mock<ILogger<DoctorService>>();
            _mockImageFileService = new Mock<IImageFileService>();
        }

        [Fact]
        public async Task GetAsync_WhenDoctorNotFound_ReturnsNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new DoctorService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.GetAsync(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(DoctorErrors.NotFound.Code);
        }

        [Fact]
        public async Task GetAsync_WhenDoctorExists_ReturnsDoctorDetails()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. Jane Smith" };
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Cardiology Clinic", Description = "Desc", Location = "Loc" };
            db.Users.Add(user);
            db.Clinics.Add(clinic);

            var doctor = new Doctor
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                User = user,
                ClinicId = clinic.Id,
                Clinic = clinic,
                FullName = "Dr. Jane Smith",
                Specialization = "Cardiology",
                YearsOfExperience = 10,
                Languages = "English, Arabic",
                Price = 500,
                IsDeleted = false
            };
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();

            var service = new DoctorService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.GetAsync(doctor.Id);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.FullName.Should().Be("Dr. Jane Smith");
            result.Value.ClinicName.Should().Be("Cardiology Clinic");
            result.Value.Price.Should().Be(500);
        }

        [Fact]
        public async Task GetAll_WhenCalled_ReturnsPagedDoctorsList()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var clinic = new Clinic { Id = Guid.NewGuid(), Name = "Clinic A", Description = "Desc", Location = "Loc" };
            db.Clinics.Add(clinic);

            var user1 = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. Alice" };
            var user2 = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. Bob" };
            db.Users.AddRange(user1, user2);

            db.Doctors.Add(new Doctor
            {
                Id = Guid.NewGuid(),
                UserId = user1.Id,
                User = user1,
                ClinicId = clinic.Id,
                Clinic = clinic,
                FullName = "Dr. Alice",
                Specialization = "Neurology",
                IsDeleted = false
            });
            db.Doctors.Add(new Doctor
            {
                Id = Guid.NewGuid(),
                UserId = user2.Id,
                User = user2,
                ClinicId = clinic.Id,
                Clinic = clinic,
                FullName = "Dr. Bob",
                Specialization = "Dermatology",
                IsDeleted = false
            });
            await db.SaveChangesAsync();

            var service = new DoctorService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.GetAll(page: 1, pageSize: 10);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Data.Should().HaveCount(2);
            result.Value.TotalCount.Should().Be(2);
        }

        [Fact]
        public async Task DeleteAsync_WhenDoctorNotFound_ReturnsNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new DoctorService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.DeleteAsync(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(DoctorErrors.NotFound.Code);
        }

        [Fact]
        public async Task DeleteAsync_WhenDoctorExists_SoftDeletesDoctor()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), FullName = "Dr. Delete Me" };
            db.Users.Add(user);

            var doctor = new Doctor
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                User = user,
                FullName = "Dr. Delete Me",
                Specialization = "Surgery",
                IsDeleted = false
            };
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();

            var service = new DoctorService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);

            // Act
            var result = await service.DeleteAsync(doctor.Id);

            // Assert
            result.IsSuccess.Should().BeTrue();
            var updated = await db.Doctors.FindAsync(doctor.Id);
            updated!.IsDeleted.Should().BeTrue();
            updated.DeletedOn.Should().NotBeNull();
        }

        [Fact]
        public async Task AddReview_WhenDoctorNotFound_ReturnsNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new DoctorService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);
            var req = new AddReviewRequest { Rating = 5, Comment = "Excellent doctor!" };

            // Act
            var result = await service.AddReview(Guid.NewGuid(), "user-123", req);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(DoctorErrors.NotFound.Code);
        }

        [Fact]
        public async Task AddReview_WhenAlreadyReviewed_ReturnsAlreadyReviewedError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var doctorId = Guid.NewGuid();
            var userId = "user-123";

            db.Doctors.Add(new Doctor { Id = doctorId, FullName = "Dr. Reviewed", Specialization = "GP" });
            db.Reviews.Add(new Review { Id = Guid.NewGuid(), DoctorId = doctorId, UserId = userId, Rating = 4, Comment = "First review" });
            await db.SaveChangesAsync();

            var service = new DoctorService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);
            var req = new AddReviewRequest { Rating = 5, Comment = "Second review attempt" };

            // Act
            var result = await service.AddReview(doctorId, userId, req);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(ReviewErrors.AlreadyReviewed.Code);
        }

        [Fact]
        public async Task AddReview_WhenValid_PersistsReviewAndReturnsReviewId()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var doctorId = Guid.NewGuid();
            var userId = "user-456";

            db.Doctors.Add(new Doctor { Id = doctorId, FullName = "Dr. New Review", Specialization = "Cardio" });
            await db.SaveChangesAsync();

            var service = new DoctorService(db, _mockUserManager.Object, _mockLogger.Object, _mockImageFileService.Object);
            var req = new AddReviewRequest { Rating = 5, Comment = "Outstanding care!" };

            // Act
            var result = await service.AddReview(doctorId, userId, req);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.ReviewId.Should().NotBeEmpty();

            var savedReview = db.Reviews.FirstOrDefault(r => r.DoctorId == doctorId && r.UserId == userId);
            savedReview.Should().NotBeNull();
            savedReview!.Rating.Should().Be(5);
            savedReview.Comment.Should().Be("Outstanding care!");
        }
    }
}

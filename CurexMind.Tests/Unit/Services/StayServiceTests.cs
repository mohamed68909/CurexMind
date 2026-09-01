using CurexMind.API.Contracts.Stay.Requests;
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
    public class StayServiceTests
    {
        private readonly Mock<ILogger<StayService>> _mockLogger;

        public StayServiceTests()
        {
            _mockLogger = new Mock<ILogger<StayService>>();
        }

        [Fact]
        public async Task CreateStayAsync_WhenEndDateBeforeStartDate_ReturnsInvalidDatesError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new StayService(db, _mockLogger.Object);
            var req = new CreateStayRequest
            {
                PatientId = Guid.NewGuid(),
                Department = "ICU",
                RoomNumber = "101",
                BedNumber = "1",
                StayType = StayType.Inpatient,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(-1)
            };

            // Act
            var result = await service.CreateStayAsync(req);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be("Stay.InvalidDates");
        }

        [Fact]
        public async Task CreateStayAsync_WhenPatientNotFound_ReturnsInvalidPatientError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new StayService(db, _mockLogger.Object);
            var req = new CreateStayRequest
            {
                PatientId = Guid.NewGuid(),
                Department = "Surgery",
                RoomNumber = "202",
                BedNumber = "2",
                StayType = StayType.Inpatient,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(2)
            };

            // Act
            var result = await service.CreateStayAsync(req);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(StayErrors.InvalidPatient.Code);
        }

        [Fact]
        public async Task GetStayByIdAsync_WhenStayNotFound_ReturnsNotFoundError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new StayService(db, _mockLogger.Object);

            // Act
            var result = await service.GetStayByIdAsync(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(StayErrors.NotFound.Code);
        }

        [Fact]
        public async Task DeleteStayAsync_WhenNotFound_ReturnsNotFoundError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new StayService(db, _mockLogger.Object);

            // Act
            var result = await service.DeleteStayAsync(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(StayErrors.NotFound.Code);
        }

        [Fact]
        public async Task DeleteStayAsync_WhenFound_SetsIsDeletedTrue()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var stay = new Stay
            {
                Id = Guid.NewGuid(),
                Department = "Pediatrics",
                RoomNumber = "301",
                BedNumber = "1",
                IsDeleted = false
            };
            db.Stays.Add(stay);
            await db.SaveChangesAsync();

            var service = new StayService(db, _mockLogger.Object);

            // Act
            var result = await service.DeleteStayAsync(stay.Id);

            // Assert
            result.IsSuccess.Should().BeTrue();
            var updated = await db.Stays.FindAsync(stay.Id);
            updated!.IsDeleted.Should().BeTrue();
        }
    }
}

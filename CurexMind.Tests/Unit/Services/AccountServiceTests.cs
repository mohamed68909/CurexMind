using CurexMind.API.Contracts.Authentications.Requests;
using CurexMind.API.Entities;
using CurexMind.API.Errors;
using CurexMind.API.Services;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class AccountServiceTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;

        public AccountServiceTests()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        }

        [Fact]
        public async Task GetUserProfile_WhenUserIdIsEmpty_ReturnsUserNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new AccountService(_mockUserManager.Object, db);

            // Act
            var result = await service.GetUserProfile(string.Empty);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.NotFound.Code);
        }

        [Fact]
        public async Task GetUserProfile_WhenUserDoesNotExist_ReturnsUserNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new AccountService(_mockUserManager.Object, db);

            // Act
            var result = await service.GetUserProfile(Guid.NewGuid().ToString());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.NotFound.Code);
        }

        [Fact]
        public async Task GetUserProfile_WhenUserIsDisabled_ReturnsUserNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var userId = Guid.NewGuid().ToString();
            db.Users.Add(new ApplicationUser
            {
                Id = userId,
                FullName = "Disabled User",
                Email = "disabled@test.com",
                UserName = "disabled@test.com",
                IsDisabled = true
            });
            await db.SaveChangesAsync();

            var service = new AccountService(_mockUserManager.Object, db);

            // Act
            var result = await service.GetUserProfile(userId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.NotFound.Code);
        }

        [Fact]
        public async Task ChangePasswordAsync_WhenUserNotFound_ReturnsUserNotFound()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            _mockUserManager.Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            var service = new AccountService(_mockUserManager.Object, db);
            var request = new ChangePasswordRequest("OldPassword123!", "NewPassword123!");

            // Act
            var result = await service.ChangePasswordAsync(Guid.NewGuid().ToString(), request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.NotFound.Code);
        }

        [Fact]
        public async Task ChangePasswordAsync_WhenPasswordChangeFails_ReturnsError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), Email = "user@test.com" };

            _mockUserManager.Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);
            _mockUserManager.Setup(m => m.ChangePasswordAsync(user, "WrongPassword", "NewPassword123!"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Code = "PasswordMismatch", Description = "Incorrect password." }));

            var service = new AccountService(_mockUserManager.Object, db);
            var request = new ChangePasswordRequest("WrongPassword", "NewPassword123!");

            // Act
            var result = await service.ChangePasswordAsync(user.Id, request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be("PasswordMismatch");
            result.Error.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        [Fact]
        public async Task ChangePasswordAsync_WhenPasswordChangeSucceeds_ReturnsSuccess()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), Email = "user@test.com" };

            _mockUserManager.Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);
            _mockUserManager.Setup(m => m.ChangePasswordAsync(user, "CurrentPassword123!", "NewPassword123!"))
                .ReturnsAsync(IdentityResult.Success);

            var service = new AccountService(_mockUserManager.Object, db);
            var request = new ChangePasswordRequest("CurrentPassword123!", "NewPassword123!");

            // Act
            var result = await service.ChangePasswordAsync(user.Id, request);

            // Assert
            result.IsSuccess.Should().BeTrue();
        }
    }
}

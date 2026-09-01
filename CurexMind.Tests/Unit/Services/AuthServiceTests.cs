using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Authentications.Requests;
using CurexMind.API.Entities;
using CurexMind.API.Errors;
using CurexMind.API.Helpers;
using CurexMind.API.Services;
using CurexMind.API.Services.Interface;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Moq;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
        private readonly Mock<SignInManager<ApplicationUser>> _mockSignInManager;
        private readonly Mock<IJwtProvider> _mockJwtProvider;
        private readonly Mock<IUserHelpers> _mockUserHelpers;

        public AuthServiceTests()
        {
            var userStore = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            var contextAccessor = new Mock<IHttpContextAccessor>();
            var claimsFactory = new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>();
            _mockSignInManager = new Mock<SignInManager<ApplicationUser>>(
                _mockUserManager.Object, contextAccessor.Object, claimsFactory.Object, null!, null!, null!, null!);

            _mockJwtProvider = new Mock<IJwtProvider>();
            _mockUserHelpers = new Mock<IUserHelpers>();
        }

        [Fact]
        public async Task SignUpAsync_WhenEmailAlreadyExists_ReturnsDuplicatedEmailError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var existingUser = new ApplicationUser { Email = "existing@curexmind.local", UserName = "existing" };
            db.Users.Add(existingUser);
            await db.SaveChangesAsync();

            _mockUserManager.Setup(m => m.Users).Returns(db.Users);

            var service = new AuthService(
                _mockUserManager.Object,
                _mockJwtProvider.Object,
                _mockSignInManager.Object,
                _mockUserHelpers.Object,
                db);

            var request = new SignUpRequest("New Name", "existing@curexmind.local", "newuser", "Password@123!", "Password@123!", "123 Address", "01234567890");

            // Act
            var result = await service.SignUpAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.DuplicatedEmail.Code);
        }

        [Fact]
        public async Task SignUpAsync_WhenCreateFails_ReturnsError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            _mockUserManager.Setup(m => m.Users).Returns(db.Users);
            _mockUserHelpers.Setup(h => h.GetUserName(It.IsAny<string>())).Returns("testuser");
            _mockUserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Code = "PasswordTooShort", Description = "Password too short." }));

            var service = new AuthService(
                _mockUserManager.Object,
                _mockJwtProvider.Object,
                _mockSignInManager.Object,
                _mockUserHelpers.Object,
                db);

            var request = new SignUpRequest("Test Name", "newuser@curexmind.local", "newuser", "123", "123", "Address", "01234567890");

            // Act
            var result = await service.SignUpAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be("PasswordTooShort");
        }

        [Fact]
        public async Task SignUpAsync_WhenSuccessful_CreatesUserAndLinkedPatientRecord()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var userId = Guid.NewGuid().ToString();

            _mockUserManager.Setup(m => m.Users).Returns(db.Users);
            _mockUserHelpers.Setup(h => h.GetUserName(It.IsAny<string>())).Returns("validuser");
            _mockUserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .Callback<ApplicationUser, string>((u, p) => u.Id = userId)
                .ReturnsAsync(IdentityResult.Success);
            _mockUserManager.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), DefaultRoles.Patient.Name))
                .ReturnsAsync(IdentityResult.Success);
            _mockUserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { DefaultRoles.Patient.Name });
            _mockUserManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(IdentityResult.Success);

            _mockJwtProvider.Setup(j => j.GenerateToken(
                It.IsAny<ApplicationUser>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<IEnumerable<int>?>(),
                It.IsAny<IEnumerable<string>?>()))
                .Returns(("sample-jwt-token", 3600));

            var service = new AuthService(
                _mockUserManager.Object,
                _mockJwtProvider.Object,
                _mockSignInManager.Object,
                _mockUserHelpers.Object,
                db);

            var request = new SignUpRequest("Valid User", "validuser@curexmind.local", "validuser", "Password@123!", "Password@123!", "123 Street", "01122334455");

            // Act
            var result = await service.SignUpAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Token.Should().Be("sample-jwt-token");

            // Check linked patient was created
            var patient = db.Patients.FirstOrDefault(p => p.UserId == userId);
            patient.Should().NotBeNull();
            patient!.Address.Should().Be("123 Street");
        }

        [Fact]
        public async Task SignInAsync_WhenUserNotFound_ReturnsInvalidCredentials()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            _mockUserManager.Setup(m => m.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            var service = new AuthService(
                _mockUserManager.Object,
                _mockJwtProvider.Object,
                _mockSignInManager.Object,
                _mockUserHelpers.Object,
                db);

            var request = new SignInEmailRequest("nonexistent@curexmind.local", "Password@123!");

            // Act
            var result = await service.SignInAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.InvalidCredentials.Code);
        }

        [Fact]
        public async Task SignInAsync_WhenUserIsDisabled_ReturnsUserDisabledError()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                Email = "disabled@curexmind.local",
                IsDisabled = true
            };
            _mockUserManager.Setup(m => m.FindByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var service = new AuthService(
                _mockUserManager.Object,
                _mockJwtProvider.Object,
                _mockSignInManager.Object,
                _mockUserHelpers.Object,
                db);

            var request = new SignInEmailRequest(user.Email, "Password@123!");

            // Act
            var result = await service.SignInAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.UserDisabled.Code);
        }

        [Fact]
        public async Task SignInAsync_WhenPasswordIncorrect_ReturnsInvalidCredentials()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                Email = "user@curexmind.local",
                IsDisabled = false
            };
            _mockUserManager.Setup(m => m.FindByEmailAsync(user.Email))
                .ReturnsAsync(user);
            _mockSignInManager.Setup(s => s.PasswordSignInAsync(user, "WrongPassword", false, true))
                .ReturnsAsync(SignInResult.Failed);

            var service = new AuthService(
                _mockUserManager.Object,
                _mockJwtProvider.Object,
                _mockSignInManager.Object,
                _mockUserHelpers.Object,
                db);

            var request = new SignInEmailRequest(user.Email, "WrongPassword");

            // Act
            var result = await service.SignInAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.InvalidCredentials.Code);
        }

        [Fact]
        public async Task RevokeAsync_WhenTokenIsInvalid_ReturnsInvalidToken()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            _mockJwtProvider.Setup(j => j.ValidateToken(It.IsAny<string>()))
                .Returns((string?)null);

            var service = new AuthService(
                _mockUserManager.Object,
                _mockJwtProvider.Object,
                _mockSignInManager.Object,
                _mockUserHelpers.Object,
                db);

            var request = new LogOutRequest("invalid-token", "refresh-token");

            // Act
            var result = await service.RevokeAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Code.Should().Be(UserErrors.InvalidToken.Code);
        }
    }
}

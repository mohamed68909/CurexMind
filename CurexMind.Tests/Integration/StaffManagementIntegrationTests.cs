using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Authentications.Requests;
using CurexMind.API.Contracts.Authentications.Respones;
using CurexMind.API.Contracts.Staff.Requests;
using CurexMind.API.Contracts.Staff.Responses;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class StaffManagementIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public StaffManagementIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData(DefaultRoles.Nurse.Name)]
        [InlineData(DefaultRoles.Manager.Name)]
        [InlineData(DefaultRoles.Accountant.Name)]
        [InlineData(DefaultRoles.LabTechnician.Name)]
        [InlineData(DefaultRoles.Pharmacist.Name)]
        public async Task Admin_CanCreateStaffMember_AndStaffCanLogin(string role)
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();
            var email = $"{role.ToLower()}_{Guid.NewGuid():N}@test.curexmind.local";
            var phone = $"010{Random.Shared.Next(10000000, 99999999)}";
            var request = new CreateStaffRequest(
                FullName: $"Test {role} Staff",
                Email: email,
                UserName: email,
                PhoneNumber: phone,
                Password: "StaffPassword@123!",
                Role: role,
                ClinicId: CustomWebApplicationFactory.TestClinicId
            );

            // Act: Create staff
            var response = await adminClient.PostAsJsonAsync("/api/staff", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var staff = await response.Content.ReadFromJsonAsync<StaffDetailsResponse>();
            staff.Should().NotBeNull();
            staff!.Role.Should().Be(role);
            staff.ClinicId.Should().Be(CustomWebApplicationFactory.TestClinicId);
            staff.IsDisabled.Should().BeFalse();

            // Act: Verify newly created staff can log in
            var anonymousClient = _factory.CreateAnonymousClient();
            var loginResponse = await anonymousClient.PostAsJsonAsync("/api/auth/sign-in", new SignInEmailRequest(
                email,
                "StaffPassword@123!"
            ));

            // Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var auth = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
            auth.Should().NotBeNull();
            auth!.Token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Admin_CanToggleStaffStatus_DeactivatedStaffCannotLogin()
        {
            // Arrange: Create a staff member
            var adminClient = _factory.CreateAdminClient();
            var email = $"toggle_{Guid.NewGuid():N}@test.curexmind.local";
            var request = new CreateStaffRequest(
                FullName: "Toggleable Staff",
                Email: email,
                UserName: email,
                PhoneNumber: $"010{Random.Shared.Next(10000000, 99999999)}",
                Password: "TogglePass@123!",
                Role: DefaultRoles.Nurse.Name,
                ClinicId: CustomWebApplicationFactory.TestClinicId
            );

            var createRes = await adminClient.PostAsJsonAsync("/api/staff", request);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var staff = await createRes.Content.ReadFromJsonAsync<StaffDetailsResponse>();

            // Act 1: Toggle status (deactivate)
            var patchRes = await adminClient.PatchAsync($"/api/staff/{staff!.Id}/toggle-status", null);
            patchRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var toggled = await patchRes.Content.ReadFromJsonAsync<StaffDetailsResponse>();
            toggled!.IsDisabled.Should().BeTrue();

            // Act 2: Try to log in as deactivated staff -> Forbidden
            var anonymousClient = _factory.CreateAnonymousClient();
            var loginRes = await anonymousClient.PostAsJsonAsync("/api/auth/sign-in", new SignInEmailRequest(
                email,
                "TogglePass@123!"
            ));

            loginRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Staff_CannotDeactivateSelf_ReturnsBadRequest()
        {
            // Arrange: Admin tries to deactivate admin account
            var adminClient = _factory.CreateAdminClient();

            // Act
            var response = await adminClient.PatchAsync($"/api/staff/{CustomWebApplicationFactory.AdminUserId}/toggle-status", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task RoleBoundaries_NurseCannotManageStaff()
        {
            // Arrange: Nurse client
            var nurseClient = _factory.CreateNurseClient();

            // Act: Try accessing staff management
            var response = await nurseClient.GetAsync("/api/staff");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Manager_CanViewAndManageStaff()
        {
            // Arrange: Manager client
            var managerClient = _factory.CreateManagerClient();

            // Act: Manager accesses staff list
            var response = await managerClient.GetAsync("/api/staff");

            // Assert: Manager has Staff.View permission
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}

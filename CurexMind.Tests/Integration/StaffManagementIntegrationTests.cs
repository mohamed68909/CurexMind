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

        [Fact]
        public async Task Manager_CannotCreateAdminAccount_ReturnsForbidden()
        {
            // Arrange
            var managerClient = _factory.CreateManagerClient();
            var email = $"escalate_admin_{Guid.NewGuid():N}@test.curexmind.local";
            var request = new CreateStaffRequest(
                FullName: "Rogue Admin",
                Email: email,
                UserName: email,
                PhoneNumber: $"010{Random.Shared.Next(10000000, 99999999)}",
                Password: "AdminPassword@123!",
                Role: DefaultRoles.Admin.Name,
                ClinicId: CustomWebApplicationFactory.TestClinicId
            );

            // Act
            var response = await managerClient.PostAsJsonAsync("/api/staff", request);

            // Assert: Manager -> Admin privilege escalation must be blocked with 403 Forbidden
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Manager_CannotPromoteStaffToAdmin_OrModifyAdminAccount_ReturnsForbidden()
        {
            // Arrange: Create a nurse first as Admin
            var adminClient = _factory.CreateAdminClient();
            var nurseEmail = $"nurse_esc_{Guid.NewGuid():N}@test.curexmind.local";
            var nursePhone = $"010{Random.Shared.Next(10000000, 99999999)}";
            var createRes = await adminClient.PostAsJsonAsync("/api/staff", new CreateStaffRequest(
                FullName: "Regular Nurse",
                Email: nurseEmail,
                UserName: nurseEmail,
                PhoneNumber: nursePhone,
                Password: "NursePassword@123!",
                Role: DefaultRoles.Nurse.Name,
                ClinicId: CustomWebApplicationFactory.TestClinicId
            ));
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var nurse = await createRes.Content.ReadFromJsonAsync<StaffDetailsResponse>();

            var managerClient = _factory.CreateManagerClient();

            // Act 1: Manager tries to promote Nurse to Admin role
            var promoteRes = await managerClient.PutAsJsonAsync($"/api/staff/{nurse!.Id}", new UpdateStaffRequest(
                FullName: "Promoted Nurse",
                PhoneNumber: nursePhone,
                Role: DefaultRoles.Admin.Name,
                ClinicId: CustomWebApplicationFactory.TestClinicId
            ));
            promoteRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);

            // Act 2: Manager tries to update existing Admin account
            var updateAdminRes = await managerClient.PutAsJsonAsync($"/api/staff/{CustomWebApplicationFactory.AdminUserId}", new UpdateStaffRequest(
                FullName: "Hijacked Admin",
                PhoneNumber: "01099991111",
                Role: DefaultRoles.Nurse.Name,
                ClinicId: CustomWebApplicationFactory.TestClinicId
            ));
            updateAdminRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);

            // Act 3: Manager tries to toggle status of Admin account
            var toggleAdminRes = await managerClient.PatchAsync($"/api/staff/{CustomWebApplicationFactory.AdminUserId}/toggle-status", null);
            toggleAdminRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);

            // Act 4: Manager tries to delete Admin account
            var deleteAdminRes = await managerClient.DeleteAsync($"/api/staff/{CustomWebApplicationFactory.AdminUserId}");
            deleteAdminRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}

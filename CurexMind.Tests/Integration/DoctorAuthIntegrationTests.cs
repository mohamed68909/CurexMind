using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Authentications.Requests;
using CurexMind.API.Contracts.Authentications.Respones;
using CurexMind.API.Contracts.Doctors.Requests;
using CurexMind.API.Contracts.Doctors.Respones;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class DoctorAuthIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DoctorAuthIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanLogin_AndReceiveDoctorIdAndDoctorRoleClaims()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();
            var loginRequest = new SignInEmailRequest(
                "doctor@test.curexmind.local",
                "DoctorPassword@123!"
            );

            // Act
            var response = await client.PostAsJsonAsync("/api/auth/sign-in", loginRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var authResult = await response.Content.ReadFromJsonAsync<AuthResponse>();
            authResult.Should().NotBeNull();
            authResult!.Token.Should().NotBeNullOrWhiteSpace();

            // Decode JWT to verify claims
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(authResult.Token);

            jwt.Claims.Should().Contain(c => c.Type == "doctorId" && c.Value == CustomWebApplicationFactory.DoctorDoctorId.ToString());
            jwt.Claims.Should().Contain(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" && c.Value == DefaultRoles.Doctor.Name);
        }

        [Fact]
        public async Task Doctor_WhenDisabled_CannotLogin()
        {
            // Arrange: create a disabled doctor in DB
            using (var scope = _factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var disabledUser = new ApplicationUser
                {
                    Id = Guid.NewGuid().ToString(),
                    UserName = "disableddoc@test.curexmind.local",
                    Email = "disableddoc@test.curexmind.local",
                    FullName = "Disabled Doctor",
                    IsDisabled = true,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(disabledUser, "DoctorPass@123!");
                await userManager.AddToRoleAsync(disabledUser, DefaultRoles.Doctor.Name);

                var doc = new Doctor
                {
                    Id = Guid.NewGuid(),
                    UserId = disabledUser.Id,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    FullName = "Disabled Doctor",
                    IsDeleted = false
                };
                db.Doctors.Add(doc);
                await db.SaveChangesAsync();
            }

            var client = _factory.CreateAnonymousClient();
            var loginRequest = new SignInEmailRequest(
                "disableddoc@test.curexmind.local",
                "DoctorPass@123!"
            );

            // Act
            var response = await client.PostAsJsonAsync("/api/auth/sign-in", loginRequest);

            // Assert: forbidden / disabled
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Admin_CreateDoctor_WithPasswordAndRole_Succeeds()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();
            var docEmail = $"newdoc_{Guid.NewGuid():N}@test.curexmind.local";

            using var form = new MultipartFormDataContent();
            form.Add(new StringContent("Dr. Created By Admin"), nameof(CreateDoctorRequest.FullName));
            form.Add(new StringContent(docEmail), nameof(CreateDoctorRequest.Email));
            form.Add(new StringContent(docEmail), nameof(CreateDoctorRequest.UserName));
            form.Add(new StringContent("01555555555"), nameof(CreateDoctorRequest.PhoneNumber));
            form.Add(new StringContent("DoctorSecretPass@123!"), nameof(CreateDoctorRequest.Password));
            form.Add(new StringContent($"LIC-{Guid.NewGuid():N}"), nameof(CreateDoctorRequest.LicenseNumber));
            form.Add(new StringContent("Neurology"), nameof(CreateDoctorRequest.Specialization));
            form.Add(new StringContent("8"), nameof(CreateDoctorRequest.YearsOfExperience));
            form.Add(new StringContent("Arabic, English"), nameof(CreateDoctorRequest.Languages));
            form.Add(new StringContent("Expert in neuro"), nameof(CreateDoctorRequest.Bio));
            form.Add(new StringContent("750"), nameof(CreateDoctorRequest.Price));
            form.Add(new StringContent(CustomWebApplicationFactory.TestClinicId.ToString()), nameof(CreateDoctorRequest.ClinicId));

            // Act
            var response = await adminClient.PostAsync("/api/doctors", form);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdDoc = await response.Content.ReadFromJsonAsync<DoctorDetailsResponse>();
            createdDoc.Should().NotBeNull();

            // Verify the newly created doctor can now log in
            var client = _factory.CreateAnonymousClient();
            var loginResponse = await client.PostAsJsonAsync("/api/auth/sign-in", new SignInEmailRequest(
                docEmail,
                "DoctorSecretPass@123!"
            ));

            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var auth = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
            auth.Should().NotBeNull();

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(auth!.Token);
            jwt.Claims.Should().Contain(c => c.Type == "doctorId" && c.Value == createdDoc!.Id.ToString());
            jwt.Claims.Should().Contain(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" && c.Value == DefaultRoles.Doctor.Name);
        }
    }
}

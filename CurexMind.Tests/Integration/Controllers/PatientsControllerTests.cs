using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration.Controllers
{
    public class PatientsControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PatientsControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetAllPatients_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync("/api/Patients");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetAllPatients_WhenAdmin_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.GetAsync("/api/Patients");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetPatientById_WhenOwnerPatient_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.GetAsync($"/api/Patients/{CustomWebApplicationFactory.PatientAPatientId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetPatientById_WhenAccessingOtherPatientDetails_ReturnsForbidden()
        {
            // Arrange: Patient B attempts to access Patient A's details (BOLA)
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientBPatientId,
                userId: CustomWebApplicationFactory.PatientBUserId,
                email: "patientb@test.curexmind.local");

            // Act
            var response = await client.GetAsync($"/api/Patients/{CustomWebApplicationFactory.PatientAPatientId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetPatientInvoices_WhenAccessingOtherPatientInvoices_ReturnsForbidden()
        {
            // Arrange: Patient B attempts to access Patient A's invoices (BOLA)
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientBPatientId,
                userId: CustomWebApplicationFactory.PatientBUserId,
                email: "patientb@test.curexmind.local");

            // Act
            var response = await client.GetAsync($"/api/Patients/{CustomWebApplicationFactory.PatientAPatientId}/invoices");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetPatientAppointments_WhenAccessingOtherPatientAppointments_ReturnsForbidden()
        {
            // Arrange: Patient B attempts to access Patient A's appointments (BOLA)
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientBPatientId,
                userId: CustomWebApplicationFactory.PatientBUserId,
                email: "patientb@test.curexmind.local");

            // Act
            var response = await client.GetAsync($"/api/Patients/{CustomWebApplicationFactory.PatientAPatientId}/appointments");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task DeletePatient_WhenNonAdmin_ReturnsForbidden()
        {
            // Arrange: Patient A tries to delete a patient record
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.DeleteAsync($"/api/Patients/{CustomWebApplicationFactory.PatientAPatientId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task UpdatePatient_WhenEmailChanges_UpdatesNormalizedEmailForLoginLookup()
        {
            // Arrange: Create an isolated patient first
            var adminClient = _factory.CreateAdminClient();
            var originalEmail = $"pat_orig_{Guid.NewGuid():N}@test.curexmind.local";
            var updatedEmail = $"pat_new_{Guid.NewGuid():N}@test.curexmind.local";
            var originalUserName = originalEmail;
            var phone = $"010{Random.Shared.Next(10000000, 99999999)}";
            var nationalId = $"2950101{Random.Shared.Next(1000000, 9999999)}";

            using var createForm = new MultipartFormDataContent();
            createForm.Add(new StringContent("Email Update Patient"), nameof(PatientRequestDto.FullName));
            createForm.Add(new StringContent(originalUserName), nameof(PatientRequestDto.UserName));
            createForm.Add(new StringContent(originalEmail), nameof(PatientRequestDto.Email));
            createForm.Add(new StringContent(phone), nameof(PatientRequestDto.PhoneNumber));
            createForm.Add(new StringContent(nationalId), nameof(PatientRequestDto.NationalId));
            createForm.Add(new StringContent(((int)Gender.Male).ToString()), nameof(PatientRequestDto.Gender));
            createForm.Add(new StringContent(((int)SocialStatus.Single).ToString()), nameof(PatientRequestDto.SocialStatus));
            createForm.Add(new StringContent("1995-01-01"), nameof(PatientRequestDto.DateOfBirth));

            var createRes = await adminClient.PostAsync("/api/Patients", createForm);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await createRes.Content.ReadFromJsonAsync<PatientCreateResponseDto>();
            created.Should().NotBeNull();

            // Act: Update patient with new email and new username
            using var updateForm = new MultipartFormDataContent();
            updateForm.Add(new StringContent("Email Update Patient"), nameof(PatientRequestDto.FullName));
            updateForm.Add(new StringContent(updatedEmail), nameof(PatientRequestDto.UserName));
            updateForm.Add(new StringContent(updatedEmail), nameof(PatientRequestDto.Email));
            updateForm.Add(new StringContent(phone), nameof(PatientRequestDto.PhoneNumber));
            updateForm.Add(new StringContent(nationalId), nameof(PatientRequestDto.NationalId));
            updateForm.Add(new StringContent(((int)Gender.Male).ToString()), nameof(PatientRequestDto.Gender));
            updateForm.Add(new StringContent(((int)SocialStatus.Single).ToString()), nameof(PatientRequestDto.SocialStatus));
            updateForm.Add(new StringContent("1995-01-01"), nameof(PatientRequestDto.DateOfBirth));

            var updateRes = await adminClient.PutAsync($"/api/Patients/{created!.PatientId}", updateForm);

            // Assert
            updateRes.StatusCode.Should().Be(HttpStatusCode.OK);

            using var scope = _factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var foundByNewEmail = await userManager.FindByEmailAsync(updatedEmail);
            var foundByOldEmail = await userManager.FindByEmailAsync(originalEmail);

            foundByOldEmail.Should().BeNull();
            foundByNewEmail.Should().NotBeNull();
            foundByNewEmail!.NormalizedEmail.Should().Be(updatedEmail.ToUpperInvariant());
            foundByNewEmail.NormalizedUserName.Should().Be(updatedEmail.ToUpperInvariant());
            foundByNewEmail.EmailConfirmed.Should().BeTrue();
        }
    }
}

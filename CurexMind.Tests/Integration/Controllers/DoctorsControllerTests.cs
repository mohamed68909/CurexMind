using CurexMind.API.Contracts.Doctors.Requests;
using CurexMind.API.Contracts.Doctors.Respones;
using CurexMind.API.Contracts.Review.Requests;
using CurexMind.API.Data;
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
    public class DoctorsControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DoctorsControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetAllDoctors_WhenAnonymous_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync("/api/Doctors");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetDoctorById_WhenDoctorDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync($"/api/Doctors/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task DeleteDoctor_WhenCallerIsPatient_ReturnsForbidden()
        {
            // Arrange: Non-admin tries to delete a doctor
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.DeleteAsync($"/api/Doctors/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task AddReview_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();
            var req = new AddReviewRequest { UserId = CustomWebApplicationFactory.PatientAUserId, Rating = 5, Comment = "Review comment" };

            // Act
            var response = await client.PostAsJsonAsync($"/api/Doctors/{Guid.NewGuid()}/reviews", req);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task AddReview_WhenPatientReviewsExistingDoctor_ReturnsCreated()
        {
            // Arrange: Create a doctor in DB
            var doctorId = Guid.NewGuid();
            var clinicId = Guid.NewGuid();
            var doctorUserId = Guid.NewGuid().ToString();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var clinic = new Clinic { Id = clinicId, Name = "Review Test Clinic 2", Description = "Desc", Location = "Loc" };
                var doctorUser = new ApplicationUser { Id = doctorUserId, FullName = "Dr. Reviewed Person 2" };
                var doctor = new Doctor { Id = doctorId, UserId = doctorUserId, User = doctorUser, ClinicId = clinicId, Clinic = clinic, FullName = "Dr. Reviewed Person 2", Specialization = "Neurology" };

                db.Clinics.Add(clinic);
                db.Users.Add(doctorUser);
                db.Doctors.Add(doctor);
                await db.SaveChangesAsync();
            }

            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            var req = new AddReviewRequest { UserId = CustomWebApplicationFactory.PatientAUserId, Rating = 5, Comment = "Amazing care by the doctor!" };

            // Act
            var response = await client.PostAsJsonAsync($"/api/Doctors/{doctorId}/reviews", req);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        [Fact]
        public async Task UpdateDoctor_WhenEmailChanges_UpdatesNormalizedEmailForLoginLookup()
        {
            // Arrange: Create an isolated doctor with UserName == Email
            var adminClient = _factory.CreateAdminClient();
            var originalEmail = $"doc_orig_{Guid.NewGuid():N}@test.curexmind.local";
            var updatedEmail = $"doc_new_{Guid.NewGuid():N}@test.curexmind.local";
            var phone = $"011{Random.Shared.Next(10000000, 99999999)}";
            var licenseNo = $"LIC-UPD-{Guid.NewGuid():N}";

            using var createForm = new MultipartFormDataContent();
            createForm.Add(new StringContent("Dr. Email Update"), nameof(CreateDoctorRequest.FullName));
            createForm.Add(new StringContent(originalEmail), nameof(CreateDoctorRequest.Email));
            createForm.Add(new StringContent(originalEmail), nameof(CreateDoctorRequest.UserName));
            createForm.Add(new StringContent(phone), nameof(CreateDoctorRequest.PhoneNumber));
            createForm.Add(new StringContent("DoctorPass@123!"), nameof(CreateDoctorRequest.Password));
            createForm.Add(new StringContent("Internal Medicine"), nameof(CreateDoctorRequest.Specialization));
            createForm.Add(new StringContent(licenseNo), nameof(CreateDoctorRequest.LicenseNumber));
            createForm.Add(new StringContent("MD"), nameof(CreateDoctorRequest.Qualifications));
            createForm.Add(new StringContent("Board"), nameof(CreateDoctorRequest.Certifications));
            createForm.Add(new StringContent(((int)Gender.Female).ToString()), nameof(CreateDoctorRequest.Gender));
            createForm.Add(new StringContent("8"), nameof(CreateDoctorRequest.YearsOfExperience));
            createForm.Add(new StringContent("30"), nameof(CreateDoctorRequest.ConsultationDurationMinutes));
            createForm.Add(new StringContent("Arabic, English"), nameof(CreateDoctorRequest.Languages));
            createForm.Add(new StringContent("Specialist"), nameof(CreateDoctorRequest.Bio));
            createForm.Add(new StringContent("400"), nameof(CreateDoctorRequest.Price));
            createForm.Add(new StringContent(CustomWebApplicationFactory.TestClinicId.ToString()), nameof(CreateDoctorRequest.ClinicId));

            var createRes = await adminClient.PostAsync("/api/Doctors", createForm);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await createRes.Content.ReadFromJsonAsync<DoctorDetailsResponse>();
            created.Should().NotBeNull();

            // Act: Update doctor with a new email
            using var updateForm = new MultipartFormDataContent();
            updateForm.Add(new StringContent("Dr. Email Update"), nameof(UpdateDoctorRequest.FullName));
            updateForm.Add(new StringContent(updatedEmail), nameof(UpdateDoctorRequest.Email));
            updateForm.Add(new StringContent(phone), nameof(UpdateDoctorRequest.PhoneNumber));
            updateForm.Add(new StringContent("Internal Medicine"), nameof(UpdateDoctorRequest.Specialization));
            updateForm.Add(new StringContent(licenseNo), nameof(UpdateDoctorRequest.LicenseNumber));
            updateForm.Add(new StringContent("MD"), nameof(UpdateDoctorRequest.Qualifications));
            updateForm.Add(new StringContent("Board"), nameof(UpdateDoctorRequest.Certifications));
            updateForm.Add(new StringContent(((int)Gender.Female).ToString()), nameof(UpdateDoctorRequest.Gender));
            updateForm.Add(new StringContent("8"), nameof(UpdateDoctorRequest.YearsOfExperience));
            updateForm.Add(new StringContent("30"), nameof(UpdateDoctorRequest.ConsultationDurationMinutes));
            updateForm.Add(new StringContent("Arabic, English"), nameof(UpdateDoctorRequest.Languages));
            updateForm.Add(new StringContent("Specialist"), nameof(UpdateDoctorRequest.Bio));
            updateForm.Add(new StringContent("450"), nameof(UpdateDoctorRequest.Price));
            updateForm.Add(new StringContent(CustomWebApplicationFactory.TestClinicId.ToString()), nameof(UpdateDoctorRequest.ClinicId));

            var updateRes = await adminClient.PutAsync($"/api/Doctors/{created!.Id}", updateForm);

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

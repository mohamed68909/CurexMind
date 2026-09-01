using CurexMind.API.Contracts.Review.Requests;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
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
    }
}

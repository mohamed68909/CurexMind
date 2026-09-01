using CurexMind.API.Contracts.Clinic.Requests;
using CurexMind.API.Contracts.Clinic.Respones;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ClinicManagementIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ClinicManagementIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Admin_CanCreateClinicBranch_Successfully()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();
            var uniqueName = $"Branch_{Guid.NewGuid():N}";
            var request = new CreateClinicRequest(
                Name: uniqueName,
                Location: "77 Nile Corniche, Giza",
                Description: "Specialized branch for pediatric and dental care",
                PhoneNumber: "01099887766",
                Email: "giza@curexmind.local",
                OpeningTime: new TimeSpan(8, 0, 0),
                ClosingTime: new TimeSpan(20, 0, 0),
                WorkingDays: "Saturday to Thursday",
                IsActive: true
            );

            // Act
            var response = await adminClient.PostAsJsonAsync("/api/clinics", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var clinic = await response.Content.ReadFromJsonAsync<ClinicDetailsResponse>();
            clinic.Should().NotBeNull();
            clinic!.Name.Should().Be(uniqueName);
            clinic.Location.Should().Be("77 Nile Corniche, Giza");
            clinic.PhoneNumber.Should().Be("01099887766");
            clinic.IsActive.Should().BeTrue();
        }

        [Fact]
        public async Task NonAdmin_CannotCreateClinicBranch_ReturnsForbidden()
        {
            // Arrange: Patient client
            var patientClient = _factory.CreatePatientClient(CustomWebApplicationFactory.PatientAPatientId);
            var request = new CreateClinicRequest(
                Name: $"Unauthorized_{Guid.NewGuid():N}",
                Location: "Somewhere",
                Description: null,
                PhoneNumber: null,
                Email: null,
                OpeningTime: null,
                ClosingTime: null,
                WorkingDays: null,
                IsActive: true
            );

            // Act
            var response = await patientClient.PostAsJsonAsync("/api/clinics", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetAll_WithSearchAndPaging_FiltersCorrectly()
        {
            // Arrange: Admin creates a specifically named clinic
            var adminClient = _factory.CreateAdminClient();
            var searchKey = $"Searchable_{Guid.NewGuid():N}";
            var request = new CreateClinicRequest(
                Name: searchKey,
                Location: "Alexandria Branch",
                Description: "Mediterranean branch",
                PhoneNumber: null,
                Email: null,
                OpeningTime: null,
                ClosingTime: null,
                WorkingDays: null,
                IsActive: true
            );

            var createRes = await adminClient.PostAsJsonAsync("/api/clinics", request);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);

            // Act: Search for the created clinic
            var searchResponse = await adminClient.GetAsync($"/api/clinics?search={searchKey}&page=1&pageSize=10");

            // Assert
            searchResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var paged = await searchResponse.Content.ReadFromJsonAsync<PagedClinicResponse>();
            paged.Should().NotBeNull();
            paged!.Items.Should().ContainSingle(c => c.Name == searchKey);
        }

        [Fact]
        public async Task Admin_CanUpdateClinicBranch_Successfully()
        {
            // Arrange: Create a branch first
            var adminClient = _factory.CreateAdminClient();
            var initialName = $"InitialBranch_{Guid.NewGuid():N}";
            var createReq = new CreateClinicRequest(
                Name: initialName,
                Location: "Old Location",
                Description: "Old Desc",
                PhoneNumber: "01011111111",
                Email: "old@test.local",
                OpeningTime: new TimeSpan(9, 0, 0),
                ClosingTime: new TimeSpan(17, 0, 0),
                WorkingDays: "Sunday-Thursday",
                IsActive: true
            );

            var createRes = await adminClient.PostAsJsonAsync("/api/clinics", createReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await createRes.Content.ReadFromJsonAsync<ClinicDetailsResponse>();

            var updateReq = new UpdateClinicRequest(
                Name: $"UpdatedBranch_{Guid.NewGuid():N}",
                Location: "New Premium Location",
                Description: "Updated Modern Desc",
                PhoneNumber: "01022222222",
                Email: "new@test.local",
                OpeningTime: new TimeSpan(8, 0, 0),
                ClosingTime: new TimeSpan(22, 0, 0),
                WorkingDays: "All Week",
                IsActive: true
            );

            // Act
            var updateRes = await adminClient.PutAsJsonAsync($"/api/clinics/{created!.Id}", updateReq);

            // Assert
            updateRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updated = await updateRes.Content.ReadFromJsonAsync<ClinicDetailsResponse>();
            updated.Should().NotBeNull();
            updated!.Name.Should().Be(updateReq.Name);
            updated.Location.Should().Be("New Premium Location");
            updated.PhoneNumber.Should().Be("01022222222");
        }

        [Fact]
        public async Task Admin_DeleteBranchWithActiveDoctors_ReturnsBadRequest()
        {
            // Arrange: Try deleting TestClinicId which already has seeded doctors
            var adminClient = _factory.CreateAdminClient();

            // Act
            var response = await adminClient.DeleteAsync($"/api/clinics/{CustomWebApplicationFactory.TestClinicId}");

            // Assert: Cannot delete clinic with active doctors
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            problem.Should().NotBeNull();
        }

        [Fact]
        public async Task Admin_DeleteEmptyBranch_Succeeds()
        {
            // Arrange: Create an empty branch with no doctors
            var adminClient = _factory.CreateAdminClient();
            var createReq = new CreateClinicRequest(
                Name: $"EmptyBranch_{Guid.NewGuid():N}",
                Location: "No doctors here",
                Description: null,
                PhoneNumber: null,
                Email: null,
                OpeningTime: null,
                ClosingTime: null,
                WorkingDays: null,
                IsActive: true
            );

            var createRes = await adminClient.PostAsJsonAsync("/api/clinics", createReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await createRes.Content.ReadFromJsonAsync<ClinicDetailsResponse>();

            // Act
            var deleteRes = await adminClient.DeleteAsync($"/api/clinics/{created!.Id}");

            // Assert
            deleteRes.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // Querying deleted clinic returns 404 (soft-deleted)
            var getRes = await adminClient.GetAsync($"/api/clinics/{created.Id}");
            getRes.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}

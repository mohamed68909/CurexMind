using CurexMind.API.Contracts.Stay.Responses;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration.Controllers
{
    public class StaysControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public StaysControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetAllStays_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync("/api/Stay");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetAllStays_WhenPatient_ReturnsForbidden()
        {
            // Arrange
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.GetAsync("/api/Stay");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetAllStays_WhenAdmin_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.GetAsync("/api/Stay");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task DeleteStay_WhenCallerIsPatient_ReturnsForbidden()
        {
            // Arrange
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.DeleteAsync($"/api/Stay/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task CheckoutStay_WhenUnauthenticated_ReturnsUnauthorized()
        {
            var client = _factory.CreateAnonymousClient();
            var response = await client.PutAsync($"/api/Stay/{Guid.NewGuid()}/checkout", null);
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task CheckoutStay_WhenPatient_ReturnsForbidden()
        {
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            var response = await client.PutAsync($"/api/Stay/{Guid.NewGuid()}/checkout", null);
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task CheckoutStay_WhenAdminChecksOutActiveStay_ReturnsNoContentAndMarksCompleted()
        {
            // Arrange: Seed an active stay with a linked occupied bed
            var stayId = Guid.NewGuid();
            var bedId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var bed = new Bed
                {
                    Id = bedId,
                    RoomId = CustomWebApplicationFactory.InpatientRoomId,
                    BedNumber = $"Bed-CO-{Guid.NewGuid():N}"[..12],
                    Status = BedStatus.Occupied,
                    DailyRateEGP = 400m
                };
                var stay = new Stay
                {
                    Id = stayId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    BedId = bedId,
                    Department = "Internal Medicine",
                    RoomNumber = "301",
                    BedNumber = bed.BedNumber,
                    StayType = StayType.Inpatient,
                    Status = StayStatus.Active,
                    StartDate = DateTime.UtcNow.AddDays(-2)
                };
                db.Beds.Add(bed);
                db.Stays.Add(stay);
                await db.SaveChangesAsync();
            }

            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.PutAsync($"/api/Stay/{stayId}/checkout", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var updatedStay = await db.Stays.Include(s => s.Bed).FirstAsync(s => s.Id == stayId);
                updatedStay.Status.Should().Be(StayStatus.Completed);
                updatedStay.EndDate.Should().NotBeNull();
                updatedStay.Bed!.Status.Should().Be(BedStatus.Dirty);
            }

            // Act 2: Re-checking out an already completed stay returns 409 Conflict
            var secondResponse = await client.PutAsync($"/api/Stay/{stayId}/checkout", null);
            secondResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task CheckoutStay_ViaPluralStaysRoute_WhenReceptionist_ReturnsNoContent()
        {
            var stayId = Guid.NewGuid();
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Stays.Add(new Stay
                {
                    Id = stayId,
                    PatientId = CustomWebApplicationFactory.PatientBPatientId,
                    Department = "Cardiology",
                    RoomNumber = "205",
                    BedNumber = "Bed-1",
                    StayType = StayType.Inpatient,
                    Status = StayStatus.Active,
                    StartDate = DateTime.UtcNow.AddDays(-1)
                });
                await db.SaveChangesAsync();
            }

            var client = _factory.CreateReceptionistClient();

            var response = await client.PutAsync($"/api/stays/{stayId}/checkout", null);
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task CheckoutStay_WhenNotFound_ReturnsNotFound()
        {
            var client = _factory.CreateAdminClient();
            var response = await client.PutAsync($"/api/Stay/{Guid.NewGuid()}/checkout", null);
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetStayById_ReturnsExplicitRoomNumberAndBedNumber_AndAllowsNurse()
        {
            // Arrange
            var stayId = Guid.NewGuid();
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Stays.Add(new Stay
                {
                    Id = stayId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    Department = "ICU",
                    RoomNumber = "402",
                    BedNumber = "Bed-B",
                    StayType = StayType.Inpatient,
                    Status = StayStatus.Active,
                    StartDate = DateTime.UtcNow.AddDays(-1),
                    Notes = "Observation"
                });
                await db.SaveChangesAsync();
            }

            var nurseClient = _factory.CreateNurseClient();

            // Act
            var response = await nurseClient.GetAsync($"/api/Stay/{stayId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var details = await response.Content.ReadFromJsonAsync<StayDetailsResponse>();
            details.Should().NotBeNull();
            details!.Stay.RoomNumber.Should().Be("402");
            details.Stay.BedNumber.Should().Be("Bed-B");
            details.Stay.RoomBed.Should().Be("402/Bed-B");
        }
    }
}

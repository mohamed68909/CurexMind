using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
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
    }
}

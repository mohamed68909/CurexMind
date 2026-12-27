using CurexMind.API.Contracts.Dashboard;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration.Controllers
{
    public class DashboardControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DashboardControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetReceptionistSummary_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateAnonymousClient();

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetReceptionistSummary_WhenPatient_ReturnsForbidden()
        {
            // Arrange
            var client = _factory.CreatePatientClient(
                patientId: CustomWebApplicationFactory.PatientAPatientId,
                userId: CustomWebApplicationFactory.PatientAUserId,
                email: "patienta@test.curexmind.local");

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetReceptionistSummary_WhenDoctor_ReturnsForbidden()
        {
            // Arrange
            var client = _factory.CreateDoctorClient();

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetReceptionistSummary_WhenAdmin_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateAdminClient();

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetReceptionistSummary_WhenReceptionist_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateReceptionistClient();

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetReceptionistSummary_WhenManager_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateManagerClient();

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetReceptionistSummary_CapsInvoicesToFollowUp_WhilePreservingTotalUnpaidCount()
        {
            // Arrange: Seed 25 unpaid invoices so the list would exceed the cap if unbounded
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var serviceTypeId = Guid.Parse("44444444-4444-4444-4444-444444444444");

                for (int i = 0; i < 25; i++)
                {
                    db.Invoices.Add(new Invoice
                    {
                        Id = Guid.NewGuid(),
                        InvoiceNumber = $"INV-DASH-{i:D3}",
                        PatientId = CustomWebApplicationFactory.PatientAPatientId,
                        DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                        ClinicId = CustomWebApplicationFactory.TestClinicId,
                        ServiceTypeId = serviceTypeId,
                        TotalAmountEGP = 100m,
                        FinalAmountEGP = 100m,
                        PaidAmountEGP = 0m,
                        InvoiceDate = DateTime.UtcNow.AddDays(-i),
                        DueDate = DateTime.UtcNow.AddDays(i),
                        VisitDate = DateTime.UtcNow.AddDays(-i),
                        VisitTime = new TimeOnly(10, 0),
                        PaymentMethod = "Cash",
                        Status = InvoiceStatus.Due,
                        IsDeleted = false
                    });
                }

                await db.SaveChangesAsync();
            }

            var client = _factory.CreateReceptionistClient();

            // Act
            var response = await client.GetAsync($"/api/Dashboard/receptionist-summary/{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var summary = await response.Content.ReadFromJsonAsync<DashboardSummaryDto>();
            summary.Should().NotBeNull();
            summary!.UnpaidInvoicesCount.Should().BeGreaterThanOrEqualTo(25);
            summary.InvoicesToFollowUp.Should().NotBeNull();
            summary.InvoicesToFollowUp.Count.Should().BeLessThanOrEqualTo(15);
        }
    }
}

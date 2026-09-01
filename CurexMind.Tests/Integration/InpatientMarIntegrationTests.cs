using CurexMind.API.Contracts.Inpatient;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class InpatientMarIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public InpatientMarIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Nurse_CanScheduleAndAdministerInpatientMarMedication()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();
            var stayId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var stay = new Stay
                {
                    Id = stayId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    Department = "Inpatient Ward",
                    RoomNumber = "301",
                    BedNumber = "Bed-A",
                    Status = StayStatus.Active,
                    StartDate = DateTime.UtcNow
                };
                db.Stays.Add(stay);
                await db.SaveChangesAsync();
            }

            // 1. Schedule medication on MAR
            var scheduleReq = new ScheduleMarItemRequest(
                PrescriptionItemId: null,
                MedicationName: "Furosemide IV",
                Dosage: "40mg IV Push",
                Route: MedicationRoute.Intravenous,
                ScheduledTime: DateTime.UtcNow.AddHours(1),
                Notes: "Give slow IV push over 2 minutes"
            );

            var scheduleRes = await nurseClient.PostAsJsonAsync($"/api/inpatient/stays/{stayId}/mar", scheduleReq);
            scheduleRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var marItem = await scheduleRes.Content.ReadFromJsonAsync<InpatientMarItemResponse>();
            marItem.Should().NotBeNull();
            marItem!.Status.Should().Be(MarStatus.Scheduled);

            // 2. Administer medication
            var adminReq = new AdministerMarItemRequest(
                Status: MarStatus.Given,
                Notes: "Administered on schedule via left arm IV line without adverse reaction."
            );

            var adminRes = await nurseClient.PutAsJsonAsync($"/api/inpatient/mar/{marItem.Id}/administer", adminReq);
            adminRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updatedItem = await adminRes.Content.ReadFromJsonAsync<InpatientMarItemResponse>();
            updatedItem.Should().NotBeNull();
            updatedItem!.Status.Should().Be(MarStatus.Given);
            updatedItem.AdministeredTime.Should().NotBeNull();
        }
    }
}

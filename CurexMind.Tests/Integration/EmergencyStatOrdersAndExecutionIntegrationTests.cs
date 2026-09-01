using CurexMind.API.Contracts.Emergency;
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
    public class EmergencyStatOrdersAndExecutionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public EmergencyStatOrdersAndExecutionIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanPlaceStatOrder_AndNurseCanExecuteWithNotes()
        {
            // Arrange
            var docClient = _factory.CreateDoctorClient();
            var nurseClient = _factory.CreateNurseClient();
            var visitId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var visit = new EmergencyVisit
                {
                    Id = visitId,
                    EmergencyAccessionNumber = $"EMG-{DateTime.UtcNow:yyyyMM}-77001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    ChiefComplaint = "Acute dyspnea and wheezing",
                    ArrivalMode = "Walk-In",
                    AssignedBayName = "Acute Bay 3",
                    BayType = EmergencyBayType.AcuteBed,
                    Status = EmergencyVisitStatus.Triaged,
                    CurrentEsiLevel = EsiTriageLevel.Level2_Emergent
                };
                db.EmergencyVisits.Add(visit);
                await db.SaveChangesAsync();
            }

            // 1. Doctor places Stat order (Nebulized Salbutamol + IV Hydrocortisone)
            var orderReq = new CreateStatOrderRequest(
                OrderType: EmergencyStatOrderType.Medication,
                Description: "Stat Nebulized Salbutamol 5mg + IV Hydrocortisone 100mg",
                IsStat: true
            );

            var orderRes = await docClient.PostAsJsonAsync($"/api/emergency/visits/{visitId}/stat-orders", orderReq);
            orderRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var order = await orderRes.Content.ReadFromJsonAsync<EmergencyStatOrderResponse>();
            order.Should().NotBeNull();
            order!.IsStat.Should().BeTrue();
            order.IsExecuted.Should().BeFalse();

            // 2. Nurse executes Stat order
            var execReq = new ExecuteStatOrderRequest(
                ExecutionNotes: "Administered via nebulizer mask and IV push at bedside. Patient respiratory distress improved."
            );

            var execRes = await nurseClient.PostAsJsonAsync($"/api/emergency/stat-orders/{order.Id}/execute", execReq);
            execRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var executedOrder = await execRes.Content.ReadFromJsonAsync<EmergencyStatOrderResponse>();
            executedOrder.Should().NotBeNull();
            executedOrder!.IsExecuted.Should().BeTrue();
            executedOrder.ExecutedAt.Should().NotBeNull();
            executedOrder.ExecutionNotes.Should().Contain("Administered via nebulizer mask");
        }
    }
}

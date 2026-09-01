using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class DiagnosticOrdersIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DiagnosticOrdersIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndLabTech_CanOrderAndProcessDiagnosticTests()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var labTechClient = _factory.CreateLabTechnicianClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var doctorId = CustomWebApplicationFactory.DoctorId;

            var orderReq = new CreateDiagnosticOrderRequest(
                PatientId: patientId,
                DoctorId: doctorId,
                OrderType: DiagnosticOrderType.Laboratory,
                Priority: DiagnosticOrderPriority.Urgent,
                ClinicalIndication: "Suspected diabetic ketoacidosis and electrolyte derangement",
                Notes: "STAT processing requested",
                Items: new List<DiagnosticOrderItemRequest>
                {
                    new("CBC", "Complete Blood Count", "Evaluate for leukocytosis"),
                    new("BMP", "Basic Metabolic Panel (Electrolytes, Creatinine, Urea)", "Assess renal function"),
                    new("ABG", "Arterial Blood Gas", "Assess acid-base balance")
                }
            );

            // Act 1: Doctor places diagnostic order
            var createRes = await doctorClient.PostAsJsonAsync("/api/diagnostic-orders", orderReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var order = await createRes.Content.ReadFromJsonAsync<DiagnosticOrderResponse>();
            order.Should().NotBeNull();
            order!.OrderNumber.Should().StartWith("ORD-");
            order.Priority.Should().Be(DiagnosticOrderPriority.Urgent);
            order.Items.Should().HaveCount(3);

            // Act 2: Lab Technician completes test and uploads result summary
            var firstItem = order.Items.First(i => i.TestCode == "CBC");
            var updateItemReq = new UpdateDiagnosticOrderItemRequest(
                Status: DiagnosticOrderStatus.Completed,
                ResultSummary: "WBC: 14.5 (High), Hb: 13.8 g/dL, Platelets: 245,000/uL",
                Notes: "Leukocytosis with left shift"
            );

            var updateRes = await labTechClient.PutAsJsonAsync($"/api/diagnostic-orders/{order.Id}/items/{firstItem.Id}", updateItemReq);
            updateRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updatedItem = await updateRes.Content.ReadFromJsonAsync<DiagnosticOrderItemResponse>();
            updatedItem!.Status.Should().Be(DiagnosticOrderStatus.Completed);
            updatedItem.ResultSummary.Should().Contain("WBC: 14.5");
        }
    }
}

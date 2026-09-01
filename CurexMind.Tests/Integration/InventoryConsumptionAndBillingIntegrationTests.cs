using CurexMind.API.Contracts.Inventory;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class InventoryConsumptionAndBillingIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public InventoryConsumptionAndBillingIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndNurse_CanLogDepartmentConsumption_AndDirectlyBillPatient()
        {
            // Arrange
            var mgrClient = _factory.CreateManagerClient();
            var docClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Setup OR Satellite Warehouse & Item
            var whReq = new CreateWarehouseRequest(
                Code: $"WH-{Guid.NewGuid().ToString()[..6].ToUpper()}",
                Name: "Operating Theatre Satellite Store",
                LocationType: WarehouseLocationType.OperatingRoomSatellite
            );
            var whRes = await mgrClient.PostAsJsonAsync("/api/inventory/warehouses", whReq);
            var wh = await whRes.Content.ReadFromJsonAsync<WarehouseResponse>();

            var itemReq = new CreateInventoryItemRequest(
                ItemCode: $"PRO-MESH-{Guid.NewGuid().ToString()[..6].ToUpper()}",
                Name: "Prolene Hernia Mesh 15x15cm",
                Category: InventoryCategory.SurgicalConsumable,
                UnitOfMeasure: "Piece",
                ReorderLevelQuantity: 10,
                SafetyStockQuantity: 5,
                StandardCostEGP: 650.0m
            );
            var itemRes = await mgrClient.PostAsJsonAsync("/api/inventory/items", itemReq);
            var item = await itemRes.Content.ReadFromJsonAsync<InventoryItemResponse>();

            // 2. Receive 2 Batches with different expiries to test FEFO deduction
            var batch1 = new ReceiveStockBatchRequest(
                WarehouseId: wh!.Id,
                InventoryItemId: item!.Id,
                BatchNumber: "LOT-EXP-SOON",
                ExpiryDate: DateTime.UtcNow.AddMonths(2), // Expiring sooner
                Quantity: 3,
                UnitPriceEGP: 650.0m,
                ReferenceNumber: "GRN-01",
                Notes: "Batch 1"
            );
            await mgrClient.PostAsJsonAsync("/api/inventory/batches/receive", batch1);

            var batch2 = new ReceiveStockBatchRequest(
                WarehouseId: wh.Id,
                InventoryItemId: item.Id,
                BatchNumber: "LOT-EXP-LATER",
                ExpiryDate: DateTime.UtcNow.AddMonths(12), // Expiring later
                Quantity: 5,
                UnitPriceEGP: 650.0m,
                ReferenceNumber: "GRN-02",
                Notes: "Batch 2"
            );
            await mgrClient.PostAsJsonAsync("/api/inventory/batches/receive", batch2);

            // 3. Log Consumption of 4 pieces during Hernia Repair Operation
            var consumeReq = new LogConsumptionAndBillRequest(
                WarehouseId: wh.Id,
                InventoryItemId: item.Id,
                Quantity: 4,
                PatientId: patientId,
                StayId: null,
                SurgeryBookingId: null,
                ClinicalNotes: "Used during Open Inguinal Hernia Mesh Repair in OR 2."
            );

            var consumeRes = await docClient.PostAsJsonAsync("/api/inventory/consumption/log-and-bill", consumeReq);
            consumeRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var consumption = await consumeRes.Content.ReadFromJsonAsync<ConsumptionResponse>();
            consumption.Should().NotBeNull();
            consumption!.QuantityConsumed.Should().Be(4);
            consumption.TotalCostEGP.Should().Be(2600.0m); // 4 x 650
            consumption.PatientBillingChargeId.Should().NotBeNull();

            // 4. Verify FEFO deduction: Batch 1 (3 qty) exhausted to 0, Batch 2 (5 qty) deducted to 4
            var batchesRes = await mgrClient.GetAsync($"/api/inventory/warehouses/{wh.Id}/batches");
            var batches = await batchesRes.Content.ReadFromJsonAsync<List<StockBatchResponse>>();
            batches.Should().NotBeNull();
            batches!.First(b => b.BatchNumber == "LOT-EXP-SOON").QuantityOnHand.Should().Be(0);
            batches.First(b => b.BatchNumber == "LOT-EXP-LATER").QuantityOnHand.Should().Be(4);
        }
    }
}

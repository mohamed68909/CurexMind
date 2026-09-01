using CurexMind.API.Contracts.Inventory;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class MedicalInventoryAndBatchFefoIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public MedicalInventoryAndBatchFefoIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Manager_CanCreateWarehouse_Items_ReceiveBatches_AndDetectLowStock()
        {
            // Arrange
            var mgrClient = _factory.CreateManagerClient();

            // 1. Create Warehouse
            var whReq = new CreateWarehouseRequest(
                Code: $"WH-{Guid.NewGuid().ToString()[..6].ToUpper()}",
                Name: "Main Surgical Stores",
                LocationType: WarehouseLocationType.CentralWarehouse
            );
            var whRes = await mgrClient.PostAsJsonAsync("/api/inventory/warehouses", whReq);
            whRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var wh = await whRes.Content.ReadFromJsonAsync<WarehouseResponse>();
            wh.Should().NotBeNull();

            // 2. Create Inventory Item
            var itemReq = new CreateInventoryItemRequest(
                ItemCode: $"SUT-{Guid.NewGuid().ToString()[..6].ToUpper()}",
                Name: "Vicryl 3-0 Absorbable Suture",
                Category: InventoryCategory.SurgicalConsumable,
                UnitOfMeasure: "Box",
                ReorderLevelQuantity: 20,
                SafetyStockQuantity: 10,
                StandardCostEGP: 150.0m
            );
            var itemRes = await mgrClient.PostAsJsonAsync("/api/inventory/items", itemReq);
            itemRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var item = await itemRes.Content.ReadFromJsonAsync<InventoryItemResponse>();
            item.Should().NotBeNull();

            // 3. Verify Item is currently Low Stock (0 <= 20)
            var lowStockRes1 = await mgrClient.GetAsync("/api/inventory/items/low-stock-alerts");
            lowStockRes1.StatusCode.Should().Be(HttpStatusCode.OK);
            var lowStockList1 = await lowStockRes1.Content.ReadFromJsonAsync<List<InventoryItemResponse>>();
            lowStockList1.Should().Contain(i => i.Id == item!.Id);

            // 4. Receive Batch (30 units, above reorder level)
            var batchReq = new ReceiveStockBatchRequest(
                WarehouseId: wh!.Id,
                InventoryItemId: item!.Id,
                BatchNumber: "LOT-VICRYL-2026",
                ExpiryDate: DateTime.UtcNow.AddYears(2),
                Quantity: 30,
                UnitPriceEGP: 145.0m,
                ReferenceNumber: "GRN-INITIAL-01",
                Notes: "Initial stock replenishment"
            );
            var batchRes = await mgrClient.PostAsJsonAsync("/api/inventory/batches/receive", batchReq);
            batchRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var batch = await batchRes.Content.ReadFromJsonAsync<StockBatchResponse>();
            batch.Should().NotBeNull();
            batch!.QuantityOnHand.Should().Be(30);

            // 5. Verify Item is NO LONGER Low Stock (30 > 20)
            var lowStockRes2 = await mgrClient.GetAsync("/api/inventory/items/low-stock-alerts");
            var lowStockList2 = await lowStockRes2.Content.ReadFromJsonAsync<List<InventoryItemResponse>>();
            lowStockList2.Should().NotContain(i => i.Id == item.Id);
        }
    }
}

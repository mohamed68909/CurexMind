using CurexMind.API.Contracts.Inventory;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class PurchaseOrderAndGrnLifecycleIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PurchaseOrderAndGrnLifecycleIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ManagerAndAccountant_CanManagePurchaseOrderLifecycleAndGrn()
        {
            // Arrange
            var acctClient = _factory.CreateAccountantClient();
            var mgrClient = _factory.CreateManagerClient();

            // 1. Setup Warehouse & Item
            var whReq = new CreateWarehouseRequest(
                Code: $"WH-{Guid.NewGuid().ToString()[..6].ToUpper()}",
                Name: "Central Procurement Depot",
                LocationType: WarehouseLocationType.CentralWarehouse
            );
            var whRes = await mgrClient.PostAsJsonAsync("/api/inventory/warehouses", whReq);
            var wh = await whRes.Content.ReadFromJsonAsync<WarehouseResponse>();

            var itemReq = new CreateInventoryItemRequest(
                ItemCode: $"GLV-{Guid.NewGuid().ToString()[..6].ToUpper()}",
                Name: "Sterile Nitrile Examination Gloves",
                Category: InventoryCategory.PPE_Safety,
                UnitOfMeasure: "Box",
                ReorderLevelQuantity: 50,
                SafetyStockQuantity: 20,
                StandardCostEGP: 80.0m
            );
            var itemRes = await mgrClient.PostAsJsonAsync("/api/inventory/items", itemReq);
            var item = await itemRes.Content.ReadFromJsonAsync<InventoryItemResponse>();

            // 2. Create Purchase Order (Draft)
            var poReq = new CreatePurchaseOrderRequest(
                SupplierName: "Egypt Medical Supplies Co.",
                SupplierContact: "orders@egyptmedsupplies.com",
                Notes: "Urgent replenishment for clinical operations",
                Items: new List<CreatePurchaseOrderItemRequest>
                {
                    new(InventoryItemId: item!.Id, QuantityOrdered: 100, UnitCostEGP: 75.0m)
                }
            );

            var createPoRes = await acctClient.PostAsJsonAsync("/api/inventory/purchase-orders", poReq);
            createPoRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var po = await createPoRes.Content.ReadFromJsonAsync<PurchaseOrderResponse>();
            po.Should().NotBeNull();
            po!.Status.Should().Be(PurchaseOrderStatus.Draft);
            po.TotalEstimatedCostEGP.Should().Be(7500.0m);

            // 3. Manager Approves Purchase Order
            var approveRes = await mgrClient.PostAsync($"/api/inventory/purchase-orders/{po.Id}/approve", null);
            approveRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var approvedPo = await approveRes.Content.ReadFromJsonAsync<PurchaseOrderResponse>();
            approvedPo.Should().NotBeNull();
            approvedPo!.Status.Should().Be(PurchaseOrderStatus.Approved);

            // 4. Warehouse Receives PO via Goods Received Note (GRN)
            var rcvReq = new ReceivePurchaseOrderRequest(
                ReceivingWarehouseId: wh!.Id,
                BatchNumberPrefix: "GRN-2026",
                BatchExpiryDate: DateTime.UtcNow.AddYears(3)
            );

            var rcvRes = await mgrClient.PostAsJsonAsync($"/api/inventory/purchase-orders/{po.Id}/receive", rcvReq);
            rcvRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var rcvPo = await rcvRes.Content.ReadFromJsonAsync<PurchaseOrderResponse>();
            rcvPo.Should().NotBeNull();
            rcvPo!.Status.Should().Be(PurchaseOrderStatus.FullyReceived);
            rcvPo.Items.First().QuantityReceived.Should().Be(100);

            // 5. Verify Batches Exist in Warehouse
            var batchesRes = await mgrClient.GetAsync($"/api/inventory/warehouses/{wh.Id}/batches");
            batchesRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var batches = await batchesRes.Content.ReadFromJsonAsync<List<StockBatchResponse>>();
            batches.Should().Contain(b => b.InventoryItemId == item.Id && b.QuantityOnHand == 100);
        }
    }
}

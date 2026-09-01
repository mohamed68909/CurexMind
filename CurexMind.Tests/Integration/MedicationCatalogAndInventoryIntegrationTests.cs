using CurexMind.API.Contracts.Pharmacy;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class MedicationCatalogAndInventoryIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public MedicationCatalogAndInventoryIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Pharmacist_CanCreateMedication_ReplenishBatchesAndTrackLowStock()
        {
            // Arrange
            var pharmaClient = _factory.CreatePharmacistClient();

            // 1. Create Medication in Catalog (Augmentin 1g Tablet)
            var createReq = new CreateMedicationCatalogItemRequest(
                TradeName: "Augmentin 1g",
                GenericName: "Amoxicillin / Clavulanic Acid",
                AtcCode: "J01CR02",
                DosageForm: DosageForm.Tablet,
                Strength: "1000 mg (875mg/125mg)",
                Route: "Oral",
                ScheduleClass: MedicationScheduleClass.RxOnly,
                UnitPriceEGP: 120.0m,
                ReorderThreshold: 50
            );

            var createRes = await pharmaClient.PostAsJsonAsync("/api/pharmacy/medications", createReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var med = await createRes.Content.ReadFromJsonAsync<MedicationCatalogItemResponse>();
            med.Should().NotBeNull();
            med!.TradeName.Should().Be("Augmentin 1g");
            med.TotalStockAvailable.Should().Be(0);
            med.IsLowStock.Should().BeTrue(); // Stock 0 <= Reorder 50

            // 2. Replenish Batch 1 (Expiring next year, quantity = 30)
            var batch1Req = new ReplenishInventoryBatchRequest(
                MedicationCatalogItemId: med.Id,
                ClinicId: null,
                BatchNumber: "LOT-AUG-2026-001",
                ExpiryDate: DateTime.UtcNow.AddYears(1),
                Quantity: 30,
                UnitCostEGP: 95.0m
            );

            var batch1Res = await pharmaClient.PostAsJsonAsync("/api/pharmacy/batches/replenish", batch1Req);
            batch1Res.StatusCode.Should().Be(HttpStatusCode.Created);
            var batch1 = await batch1Res.Content.ReadFromJsonAsync<MedicationInventoryBatchResponse>();
            batch1.Should().NotBeNull();
            batch1!.QuantityAvailable.Should().Be(30);

            // 3. Replenish Batch 2 (Expiring in 2 years, quantity = 40)
            var batch2Req = new ReplenishInventoryBatchRequest(
                MedicationCatalogItemId: med.Id,
                ClinicId: null,
                BatchNumber: "LOT-AUG-2026-002",
                ExpiryDate: DateTime.UtcNow.AddYears(2),
                Quantity: 40,
                UnitCostEGP: 95.0m
            );

            var batch2Res = await pharmaClient.PostAsJsonAsync("/api/pharmacy/batches/replenish", batch2Req);
            batch2Res.StatusCode.Should().Be(HttpStatusCode.Created);

            // 4. Verify Total Stock and Low-Stock Flag resolved (Total = 70 > 50)
            var getMedRes = await pharmaClient.GetAsync($"/api/pharmacy/medications/{med.Id}");
            getMedRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updatedMed = await getMedRes.Content.ReadFromJsonAsync<MedicationCatalogItemResponse>();
            updatedMed!.TotalStockAvailable.Should().Be(70);
            updatedMed.IsLowStock.Should().BeFalse();
        }
    }
}

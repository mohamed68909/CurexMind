using CurexMind.API.Contracts.Pharmacy;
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
    public class PrescriptionDispensingIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PrescriptionDispensingIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Pharmacist_CanDispensePrescription_WithFifoStockDeduction()
        {
            // Arrange
            var pharmaClient = _factory.CreatePharmacistClient();
            var prescriptionId = Guid.NewGuid();
            var medId = Guid.NewGuid();
            var batch1Id = Guid.NewGuid();
            var batch2Id = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var med = new MedicationCatalogItem
                {
                    Id = medId,
                    TradeName = "Panadol Extra 500mg",
                    GenericName = "Paracetamol / Caffeine",
                    DosageForm = DosageForm.Tablet,
                    Strength = "500mg/65mg",
                    Route = "Oral",
                    ScheduleClass = MedicationScheduleClass.OTC,
                    UnitPriceEGP = 45.0m,
                    ReorderThreshold = 20,
                    IsActive = true
                };
                db.MedicationCatalogItems.Add(med);

                // Batch 1: Expiring in 6 months, quantity = 10
                var b1 = new MedicationInventoryBatch
                {
                    Id = batch1Id,
                    MedicationCatalogItemId = medId,
                    BatchNumber = "LOT-PAN-001",
                    ExpiryDate = DateTime.UtcNow.AddMonths(6),
                    QuantityReceived = 10,
                    QuantityAvailable = 10,
                    UnitCostEGP = 30.0m
                };
                db.MedicationInventoryBatches.Add(b1);

                // Batch 2: Expiring in 18 months, quantity = 20
                var b2 = new MedicationInventoryBatch
                {
                    Id = batch2Id,
                    MedicationCatalogItemId = medId,
                    BatchNumber = "LOT-PAN-002",
                    ExpiryDate = DateTime.UtcNow.AddMonths(18),
                    QuantityReceived = 20,
                    QuantityAvailable = 20,
                    UnitCostEGP = 30.0m
                };
                db.MedicationInventoryBatches.Add(b2);

                var rxItem = new PrescriptionItem
                {
                    Id = Guid.NewGuid(),
                    PrescriptionId = prescriptionId,
                    MedicationName = "Panadol Extra",
                    Frequency = "TID PRN"
                };

                var rx = new Prescription
                {
                    Id = prescriptionId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = CustomWebApplicationFactory.DoctorId,
                    Items = new List<PrescriptionItem> { rxItem }
                };
                db.Prescriptions.Add(rx);

                await db.SaveChangesAsync();
            }

            // Act: Dispense 15 tablets (Should consume all 10 from Batch 1, and 5 from Batch 2 via FIFO)
            var dispenseReq = new DispensePrescriptionRequest(
                WitnessUserId: null,
                DispenseNotes: "Dispensed 15 tablets for pain relief",
                Items: new List<DispenseItemRequest>
                {
                    new(
                        PrescriptionItemId: null,
                        MedicationCatalogItemId: medId,
                        QuantityToDispense: 15,
                        InstructionsArabic: "قرص 3 مرات يومياً عند اللزوم",
                        InstructionsEnglish: "Take 1 tablet 3 times daily as needed"
                    )
                }
            );

            var res = await pharmaClient.PostAsJsonAsync($"/api/pharmacy/prescriptions/{prescriptionId}/dispense", dispenseReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var order = await res.Content.ReadFromJsonAsync<PrescriptionDispenseOrderResponse>();
            order.Should().NotBeNull();
            order!.DispenseStatus.Should().Be(DispenseStatus.Dispensed);
            order.TotalCostEGP.Should().Be(15 * 45.0m);
            order.Items.Count.Should().Be(2); // 2 batches allocated

            // Verify inventory deducted properly in DB
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var batch1 = await db.MedicationInventoryBatches.FindAsync(batch1Id);
                var batch2 = await db.MedicationInventoryBatches.FindAsync(batch2Id);

                batch1!.QuantityAvailable.Should().Be(0); // Fully depleted
                batch2!.QuantityAvailable.Should().Be(15); // 20 - 5 = 15 remaining
            }
        }
    }
}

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
    public class PharmacyPrintableLabelsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PharmacyPrintableLabelsIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Pharmacist_CanGenerateBilingualDispensingStickerLabels()
        {
            // Arrange
            var pharmaClient = _factory.CreatePharmacistClient();
            var orderId = Guid.NewGuid();
            var medId = Guid.NewGuid();
            var batchId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var med = new MedicationCatalogItem
                {
                    Id = medId,
                    TradeName = "Amoxil 500mg Capsule",
                    GenericName = "Amoxicillin Trihydrate",
                    DosageForm = DosageForm.Capsule,
                    Strength = "500 mg",
                    Route = "Oral",
                    ScheduleClass = MedicationScheduleClass.RxOnly,
                    UnitPriceEGP = 65.0m,
                    IsActive = true
                };
                db.MedicationCatalogItems.Add(med);

                var batch = new MedicationInventoryBatch
                {
                    Id = batchId,
                    MedicationCatalogItemId = medId,
                    BatchNumber = "LOT-AMX-555",
                    ExpiryDate = DateTime.UtcNow.AddMonths(12),
                    QuantityReceived = 100,
                    QuantityAvailable = 100,
                    UnitCostEGP = 40.0m
                };
                db.MedicationInventoryBatches.Add(batch);

                var rx = new Prescription
                {
                    Id = Guid.NewGuid(),
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = CustomWebApplicationFactory.DoctorId
                };
                db.Prescriptions.Add(rx);

                var dispenseOrder = new PrescriptionDispenseOrder
                {
                    Id = orderId,
                    PrescriptionId = rx.Id,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DispenseStatus = DispenseStatus.Dispensed,
                    TotalCostEGP = 130.0m,
                    DispensedAt = DateTime.UtcNow,
                    Items = new List<PrescriptionDispenseItem>
                    {
                        new()
                        {
                            Id = Guid.NewGuid(),
                            PrescriptionDispenseOrderId = orderId,
                            MedicationCatalogItemId = medId,
                            BatchId = batchId,
                            QuantityDispensed = 20,
                            UnitPriceEGP = 65.0m,
                            InstructionsArabic = "كبسولة كل 8 ساعات بعد الأكل لمدة 7 أيام",
                            InstructionsEnglish = "Take 1 capsule every 8 hours after meals for 7 days"
                        }
                    }
                };
                db.PrescriptionDispenseOrders.Add(dispenseOrder);

                await db.SaveChangesAsync();
            }

            // Act: Generate printable labels
            var res = await pharmaClient.GetAsync($"/api/pharmacy/dispense-orders/{orderId}/labels");

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var labels = await res.Content.ReadFromJsonAsync<List<PharmacyDispensingLabelDto>>();
            labels.Should().NotBeNull();
            labels!.Count.Should().Be(1);

            var label = labels.First();
            label.MedicationTradeName.Should().Be("Amoxil 500mg Capsule");
            label.InstructionsArabic.Should().Contain("كبسولة كل 8 ساعات");
            label.PrintableHtmlLabel.Should().Contain("صيدلية مستشفى كيوريكس مايند");
            label.PrintableHtmlLabel.Should().Contain("Amoxil 500mg Capsule");
            label.PrintableHtmlLabel.Should().Contain("LOT-AMX-555");
        }
    }
}

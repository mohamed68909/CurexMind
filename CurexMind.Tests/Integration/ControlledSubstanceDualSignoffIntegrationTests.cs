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
    public class ControlledSubstanceDualSignoffIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ControlledSubstanceDualSignoffIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Pharmacist_DispensingControlledSubstance_RequiresWitnessAndLogsInNarcoticRegister()
        {
            // Arrange
            var pharmaClient = _factory.CreatePharmacistClient();
            var prescriptionId = Guid.NewGuid();
            var morphineId = Guid.NewGuid();
            var batchId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var morphine = new MedicationCatalogItem
                {
                    Id = morphineId,
                    TradeName = "Morphine Sulfate 10mg/mL Ampoule",
                    GenericName = "Morphine Sulfate",
                    DosageForm = DosageForm.Injection,
                    Strength = "10mg/mL",
                    Route = "IV / SC",
                    ScheduleClass = MedicationScheduleClass.ControlledScheduleII, // Schedule II Narcotic
                    UnitPriceEGP = 150.0m,
                    ReorderThreshold = 10,
                    IsActive = true
                };
                db.MedicationCatalogItems.Add(morphine);

                var batch = new MedicationInventoryBatch
                {
                    Id = batchId,
                    MedicationCatalogItemId = morphineId,
                    BatchNumber = "LOT-NARCO-991",
                    ExpiryDate = DateTime.UtcNow.AddYears(1),
                    QuantityReceived = 50,
                    QuantityAvailable = 50,
                    UnitCostEGP = 100.0m
                };
                db.MedicationInventoryBatches.Add(batch);

                var rx = new Prescription
                {
                    Id = prescriptionId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    DoctorId = CustomWebApplicationFactory.DoctorId,
                    Notes = "Post-op analgesia order",
                    Items = new List<PrescriptionItem>
                    {
                        new() { Id = Guid.NewGuid(), PrescriptionId = prescriptionId, MedicationName = "Morphine 10mg", Frequency = "Q4H PRN severe pain" }
                    }
                };
                db.Prescriptions.Add(rx);

                await db.SaveChangesAsync();
            }

            // 1. Attempt to dispense WITHOUT witness -> Should fail (400)
            var dispenseWithoutWitnessReq = new DispensePrescriptionRequest(
                WitnessUserId: null,
                DispenseNotes: "Attempting narcotic dispense without witness",
                Items: new List<DispenseItemRequest>
                {
                    new(PrescriptionItemId: null, MedicationCatalogItemId: morphineId, QuantityToDispense: 5, InstructionsArabic: null, InstructionsEnglish: null)
                }
            );

            var failRes = await pharmaClient.PostAsJsonAsync($"/api/pharmacy/prescriptions/{prescriptionId}/dispense", dispenseWithoutWitnessReq);
            failRes.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            // 2. Dispense WITH witness -> Succeeds (200)
            var witnessUserId = CustomWebApplicationFactory.DoctorUserId; // Doctor witnesses dispense
            var dispenseWithWitnessReq = new DispensePrescriptionRequest(
                WitnessUserId: witnessUserId,
                DispenseNotes: "Double-checked narcotic count and concentration.",
                Items: new List<DispenseItemRequest>
                {
                    new(PrescriptionItemId: null, MedicationCatalogItemId: morphineId, QuantityToDispense: 5, InstructionsArabic: "أمبول وريدي كل 4 ساعات للألم الشديد", InstructionsEnglish: "1 ampoule IV Q4H for severe pain")
                }
            );

            var successRes = await pharmaClient.PostAsJsonAsync($"/api/pharmacy/prescriptions/{prescriptionId}/dispense", dispenseWithWitnessReq);
            successRes.StatusCode.Should().Be(HttpStatusCode.OK);

            // 3. Query Controlled Substance Register
            var logRes = await pharmaClient.GetAsync("/api/pharmacy/controlled-substances/logs");
            logRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var logs = await logRes.Content.ReadFromJsonAsync<List<ControlledSubstanceLogResponse>>();
            logs.Should().NotBeNull();
            logs!.Should().Contain(l => l.MedicationCatalogItemId == morphineId && l.QuantityDispensed == 5);
        }
    }
}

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
    public class DrugInteractionAndAllergyCheckIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public DrugInteractionAndAllergyCheckIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Pharmacist_CanDetectDrugInteractionsAndPatientAllergies()
        {
            // Arrange
            var pharmaClient = _factory.CreatePharmacistClient();
            var prescriptionId = Guid.NewGuid();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Add documented Penicillin allergy to Patient A
                var allergy = new PatientAllergy
                {
                    Id = Guid.NewGuid(),
                    PatientId = patientId,
                    Allergen = "Penicillin G",
                    Reaction = "Severe anaphylactic bronchospasm",
                    Severity = AllergySeverity.Severe,
                    DiagnosedDate = DateTime.UtcNow.AddYears(-2)
                };
                db.PatientAllergies.Add(allergy);

                // Create Prescription with Warfarin + Aspirin (Major DDI) + Amoxicillin (Allergy Alert)
                var prescription = new Prescription
                {
                    Id = prescriptionId,
                    PatientId = patientId,
                    DoctorId = CustomWebApplicationFactory.DoctorId,
                    Notes = "Discharge medications",
                    Items = new List<PrescriptionItem>
                    {
                        new() { Id = Guid.NewGuid(), PrescriptionId = prescriptionId, MedicationName = "Warfarin Sodium 5mg", Frequency = "Once daily" },
                        new() { Id = Guid.NewGuid(), PrescriptionId = prescriptionId, MedicationName = "Aspirin 81mg", Frequency = "Once daily" },
                        new() { Id = Guid.NewGuid(), PrescriptionId = prescriptionId, MedicationName = "Amoxicillin 500mg", Frequency = "TID" }
                    }
                };
                db.Prescriptions.Add(prescription);

                await db.SaveChangesAsync();
            }

            // Act: Perform interaction and allergy check
            var res = await pharmaClient.PostAsync($"/api/pharmacy/prescriptions/{prescriptionId}/check-interactions", null);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var checkResult = await res.Content.ReadFromJsonAsync<InteractionCheckResponse>();
            checkResult.Should().NotBeNull();
            checkResult!.HasMajorInteractions.Should().BeTrue();
            checkResult.HasAllergyAlerts.Should().BeTrue();

            // Verify DDI detected
            checkResult.Interactions.Should().Contain(i => i.DrugA.Contains("warfarin") && i.DrugB.Contains("aspirin"));

            // Verify Penicillin vs Amoxicillin allergy alert detected
            checkResult.AllergyAlerts.Should().Contain(a => a.Allergen.Contains("Penicillin") && a.PrescribedDrug.Contains("amoxicillin"));
        }
    }
}

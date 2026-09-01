using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class EPrescriptionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public EPrescriptionIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanIssueEPrescription_WithAutomaticAllergySafetyDetection()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var doctorId = CustomWebApplicationFactory.DoctorId;

            // First: Add a known Penicillin allergy for Patient A
            var allergyReq = new CreatePatientAllergyRequest(
                Allergen: "Amoxicillin",
                AllergenType: AllergenType.Drug,
                Severity: AllergySeverity.Severe,
                Reaction: "Generalized urticaria and facial angioedema"
            );
            await doctorClient.PostAsJsonAsync($"/api/patients/{patientId}/allergies", allergyReq);

            // Act: Create an E-Prescription containing Amoxicillin (allergic) and Paracetamol (safe)
            var prescriptionReq = new CreatePrescriptionRequest(
                PatientId: patientId,
                DoctorId: doctorId,
                Notes: "Prescription issued for respiratory tract infection",
                Items: new List<PrescriptionItemRequest>
                {
                    new(
                        MedicationName: "Amoxicillin / Clavulanate",
                        Form: MedicationForm.Tablet,
                        Strength: "1g (875/125mg)",
                        Frequency: "BID (Twice daily)",
                        Route: MedicationRoute.Oral,
                        DurationDays: 7,
                        Quantity: 14,
                        Instructions: "Take at start of meals"
                    ),
                    new(
                        MedicationName: "Paracetamol",
                        Form: MedicationForm.Tablet,
                        Strength: "500mg",
                        Frequency: "TID PRN (Three times daily as needed for fever)",
                        Route: MedicationRoute.Oral,
                        DurationDays: 5,
                        Quantity: 20,
                        Instructions: "Take with full glass of water"
                    )
                }
            );

            var rxRes = await doctorClient.PostAsJsonAsync("/api/prescriptions", prescriptionReq);

            // Assert
            rxRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var prescription = await rxRes.Content.ReadFromJsonAsync<PrescriptionResponse>();
            prescription.Should().NotBeNull();
            prescription!.PrescriptionNumber.Should().StartWith("RX-");
            prescription.Items.Should().HaveCount(2);

            // Item 1 must contain the allergy warning
            var amoxItem = prescription.Items.First(i => i.MedicationName.Contains("Amoxicillin"));
            amoxItem.AllergyWarning.Should().NotBeNullOrEmpty();
            amoxItem.AllergyWarning.Should().Contain("ALLERGY WARNING");
            amoxItem.AllergyWarning.Should().Contain("Amoxicillin");

            // Item 2 (Paracetamol) must have NO allergy warning
            var paraItem = prescription.Items.First(i => i.MedicationName.Contains("Paracetamol"));
            paraItem.AllergyWarning.Should().BeNull();
        }
    }
}

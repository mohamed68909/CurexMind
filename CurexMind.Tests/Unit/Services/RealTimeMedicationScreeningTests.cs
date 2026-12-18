using CurexMind.API.Contracts.EMR;
using CurexMind.API.Entities;
using CurexMind.API.Services;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class RealTimeMedicationScreeningTests
    {
        [Fact]
        public async Task ScreenCandidateMedicationsAsync_DetectsContraindicatedDdi()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), MedicalRecordNumber = "MRN-SCR-01" };
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var service = new EmrCdssService(db, NullLogger<EmrCdssService>.Instance);

            var request = new ScreenCandidateMedicationsRequest(
                CandidateMedications: new List<string> { "Methotrexate 15mg", "Ibuprofen 400mg" },
                IncludeActivePrescriptions: false
            );

            // Act
            var result = await service.ScreenCandidateMedicationsAsync(patient.PatientId, request, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.HasContraindications.Should().BeTrue();
            result.Value.DrugInteractions.Should().ContainSingle(i => i.Severity == "Contraindicated" && i.DrugA.Contains("methotrexate") && i.DrugB.Contains("ibuprofen"));
        }

        [Fact]
        public async Task ScreenCandidateMedicationsAsync_DetectsPatientAllergyCrossReactivity()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), MedicalRecordNumber = "MRN-SCR-02" };
            patient.Allergies.Add(new PatientAllergy
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                Allergen = "Penicillin (بنسلين)",
                Reaction = "Anaphylactic shock and urticaria",
                Severity = CurexMind.API.Enums.AllergySeverity.Severe
            });

            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            var service = new EmrCdssService(db, NullLogger<EmrCdssService>.Instance);

            var request = new ScreenCandidateMedicationsRequest(
                CandidateMedications: new List<string> { "Augmentin 1g (Amoxicillin/Clavulanate)" },
                IncludeActivePrescriptions: false
            );

            // Act
            var result = await service.ScreenCandidateMedicationsAsync(patient.PatientId, request, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.HasAllergyAlerts.Should().BeTrue();
            result.Value.AllergyAlerts.Should().ContainSingle(a => a.Severity == "High Risk" && a.PrescribedMedication.Contains("augmentin"));
        }

        [Fact]
        public async Task ScreenCandidateMedicationsAsync_ScreensAgainstActivePrescriptionsInProfile()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), MedicalRecordNumber = "MRN-SCR-03" };
            var activePrescription = new Prescription
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                DoctorId = Guid.NewGuid(),
                PrescriptionNumber = "RX-ACTIVE-1",
                IssueDate = DateTime.UtcNow.AddDays(-5),
                IsCancelled = false,
                Items = new List<PrescriptionItem>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        MedicationName = "Warfarin 5mg daily",
                        Strength = "5mg"
                    }
                }
            };

            db.Patients.Add(patient);
            db.Prescriptions.Add(activePrescription);
            await db.SaveChangesAsync();

            var service = new EmrCdssService(db, NullLogger<EmrCdssService>.Instance);

            // Doctor wants to prescribe Aspirin to a patient already on Warfarin
            var request = new ScreenCandidateMedicationsRequest(
                CandidateMedications: new List<string> { "Aspirin 81mg" },
                IncludeActivePrescriptions: true
            );

            // Act
            var result = await service.ScreenCandidateMedicationsAsync(patient.PatientId, request, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.ActiveMedicationsCount.Should().Be(1);
            result.Value.HasMajorInteractions.Should().BeTrue();
            result.Value.DrugInteractions.Should().ContainSingle(i => i.Severity == "Major" && ((i.DrugA.Contains("aspirin") && i.DrugB.Contains("warfarin")) || (i.DrugA.Contains("warfarin") && i.DrugB.Contains("aspirin"))));
        }
    }
}

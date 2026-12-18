using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Services;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class ClinicalOrderSetTests
    {
        [Fact]
        public async Task CreateOrderSetAsync_CreatesProtocolWithItemsSuccessfully()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new ClinicalOrderSetService(db);

            var request = new CreateClinicalOrderSetRequest(
                Title: "Acute Bacterial Tonsillitis Protocol",
                Specialty: "ENT",
                Description: "First-line empirical treatment protocol for acute tonsillitis",
                DiagnosisIcd10Code: "J03.90",
                DiagnosisName: "Acute tonsillitis, unspecified",
                CreatedByDoctorId: null,
                IsGlobalTemplate: true,
                Items: new List<CreateClinicalOrderSetItemRequest>
                {
                    new(
                        MedicationName: "Amoxicillin / Clavulanate",
                        Form: MedicationForm.Tablet,
                        Strength: "1000mg (1g)",
                        Frequency: "BID (Every 12 hours)",
                        Route: MedicationRoute.Oral,
                        DurationDays: 7,
                        Quantity: 14,
                        InstructionsArabic: "قرص كل 12 ساعة بعد الأكل لمدة أسبوع",
                        InstructionsEnglish: "1 tablet every 12 hours after meals for 7 days",
                        ClinicalNotes: "Finish full course"
                    ),
                    new(
                        MedicationName: "Ibuprofen",
                        Form: MedicationForm.Tablet,
                        Strength: "400mg",
                        Frequency: "TID PRN (Every 8 hours as needed)",
                        Route: MedicationRoute.Oral,
                        DurationDays: 5,
                        Quantity: 10,
                        InstructionsArabic: "قرص عند اللزوم لتسكين الألم وخفض الحرارة",
                        InstructionsEnglish: "1 tablet every 8 hours PRN for pain/fever",
                        ClinicalNotes: "Take after food"
                    )
                }
            );

            // Act
            var result = await service.CreateOrderSetAsync(request, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Title.Should().Be("Acute Bacterial Tonsillitis Protocol");
            result.Value.Specialty.Should().Be("ENT");
            result.Value.Items.Should().HaveCount(2);
            result.Value.Items[0].MedicationName.Should().Be("Amoxicillin / Clavulanate");
        }

        [Fact]
        public async Task GetOrderSetsAsync_FiltersBySpecialtyCorrectly()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var service = new ClinicalOrderSetService(db);

            await service.CreateOrderSetAsync(new CreateClinicalOrderSetRequest(
                Title: "Cardiology Protocol",
                Specialty: "Cardiology",
                Description: "Desc",
                DiagnosisIcd10Code: "I10",
                DiagnosisName: "Essential Hypertension",
                CreatedByDoctorId: null,
                IsGlobalTemplate: true,
                Items: new List<CreateClinicalOrderSetItemRequest>()
            ), CancellationToken.None);

            await service.CreateOrderSetAsync(new CreateClinicalOrderSetRequest(
                Title: "Pediatric Fever Protocol",
                Specialty: "Pediatrics",
                Description: "Desc",
                DiagnosisIcd10Code: "R50.9",
                DiagnosisName: "Fever, unspecified",
                CreatedByDoctorId: null,
                IsGlobalTemplate: true,
                Items: new List<CreateClinicalOrderSetItemRequest>()
            ), CancellationToken.None);

            // Act
            var cardioSets = await service.GetOrderSetsAsync("Cardiology", null, CancellationToken.None);

            // Assert
            cardioSets.IsSuccess.Should().BeTrue();
            cardioSets.Value.Should().ContainSingle(s => s.Title == "Cardiology Protocol");
            cardioSets.Value.Should().NotContain(s => s.Title == "Pediatric Fever Protocol");
        }

        [Fact]
        public async Task ApplyOrderSetToEncounterAsync_GeneratesPrescriptionAndLinksToEncounterInOneClick()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), MedicalRecordNumber = "MRN-ORD-01" };
            var doctor = new Doctor { Id = Guid.NewGuid(), FullName = "Dr. Robert" };
            var encounter = new ClinicalEncounter
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                ChiefComplaint = "Sore throat and high fever",
                EncounterDate = DateTime.UtcNow
            };

            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            db.ClinicalEncounters.Add(encounter);
            await db.SaveChangesAsync();

            var service = new ClinicalOrderSetService(db);

            var createdSet = await service.CreateOrderSetAsync(new CreateClinicalOrderSetRequest(
                Title: "Acute Pharyngitis Protocol",
                Specialty: "ENT",
                Description: "Quick protocol",
                DiagnosisIcd10Code: "J02.9",
                DiagnosisName: "Acute pharyngitis",
                CreatedByDoctorId: null,
                IsGlobalTemplate: true,
                Items: new List<CreateClinicalOrderSetItemRequest>
                {
                    new(
                        MedicationName: "Azithromycin",
                        Form: MedicationForm.Tablet,
                        Strength: "500mg",
                        Frequency: "OD (Once daily)",
                        Route: MedicationRoute.Oral,
                        DurationDays: 3,
                        Quantity: 3,
                        InstructionsArabic: "قرص يومياً قبل الأكل بساعة",
                        InstructionsEnglish: "1 tablet once daily before meals",
                        ClinicalNotes: null
                    )
                }
            ), CancellationToken.None);

            // Act - 1-Click Order Set Application
            var applyResult = await service.ApplyOrderSetToEncounterAsync(encounter.Id, createdSet.Value.Id, CancellationToken.None);

            // Assert
            applyResult.IsSuccess.Should().BeTrue();
            applyResult.Value.OrderSetTitle.Should().Be("Acute Pharyngitis Protocol");
            applyResult.Value.ItemsCount.Should().Be(1);

            var generatedPrescription = await db.Prescriptions
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.Id == applyResult.Value.GeneratedPrescriptionId);

            generatedPrescription.Should().NotBeNull();
            generatedPrescription!.PatientId.Should().Be(patient.PatientId);
            generatedPrescription.DoctorId.Should().Be(doctor.Id);
            generatedPrescription.EncounterId.Should().Be(encounter.Id);
            generatedPrescription.Items.Should().HaveCount(1);
            generatedPrescription.Items.First().MedicationName.Should().Be("Azithromycin");

            var updatedEncounter = await db.ClinicalEncounters.FindAsync(encounter.Id);
            updatedEncounter!.PrimaryDiagnosisCode.Should().Be("J02.9");
            updatedEncounter.PrimaryDiagnosisName.Should().Be("Acute pharyngitis");
        }
    }
}

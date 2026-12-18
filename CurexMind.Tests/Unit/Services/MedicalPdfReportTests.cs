using System.Text;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Services;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace CurexMind.Tests.Unit.Services
{
    public class MedicalPdfReportTests
    {
        [Fact]
        public async Task GeneratePrescriptionPdfAsync_GeneratesValidPdfBytes()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), MedicalRecordNumber = "MRN-PDF-01" };
            var doctor = new Doctor { Id = Guid.NewGuid(), FullName = "Dr. John Watson", Specialization = "Internal Medicine" };
            var prescription = new Prescription
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                PrescriptionNumber = "RX-2026-9999",
                IssueDate = DateTime.UtcNow,
                Items = new List<PrescriptionItem>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        MedicationName = "Amoxicillin / Clavulanate",
                        Form = MedicationForm.Tablet,
                        Strength = "1000mg",
                        Frequency = "BID",
                        Route = MedicationRoute.Oral,
                        DurationDays = 7,
                        Quantity = 14,
                        Instructions = "Take 1 tablet every 12h after food"
                    }
                }
            };

            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            db.Prescriptions.Add(prescription);
            await db.SaveChangesAsync();

            var generator = new MedicalPdfReportGenerator(db);

            // Act
            var result = await generator.GeneratePrescriptionPdfAsync(prescription.Id, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value.Length.Should().BeGreaterThan(500);

            // Verify PDF header magic bytes %PDF-
            var pdfHeader = Encoding.ASCII.GetString(result.Value.Take(5).ToArray());
            pdfHeader.Should().Be("%PDF-");
        }

        [Fact]
        public async Task GenerateEncounterMedicalReportPdfAsync_GeneratesValidPdfBytes()
        {
            // Arrange
            using var db = TestDbContextFactory.CreateInMemoryDbContext();
            var patient = new Patient { PatientId = Guid.NewGuid(), MedicalRecordNumber = "MRN-PDF-02" };
            var doctor = new Doctor { Id = Guid.NewGuid(), FullName = "Dr. Sarah Connor", Specialization = "Cardiology" };
            var encounter = new ClinicalEncounter
            {
                Id = Guid.NewGuid(),
                PatientId = patient.PatientId,
                DoctorId = doctor.Id,
                ChiefComplaint = "Palpitations and shortness of breath on exertion",
                HistoryOfPresentIllness = "Patient reports intermittent tachycardia over the last 2 weeks.",
                PhysicalExamination = "BP 135/85, HR 92 bpm, regular rhythm.",
                PrimaryDiagnosisCode = "I47.1",
                PrimaryDiagnosisName = "Supraventricular tachycardia",
                EncounterDate = DateTime.UtcNow,
                FollowUpInstructions = "Follow up in 2 weeks with 24h Holter ECG report."
            };

            db.Patients.Add(patient);
            db.Doctors.Add(doctor);
            db.ClinicalEncounters.Add(encounter);
            await db.SaveChangesAsync();

            var generator = new MedicalPdfReportGenerator(db);

            // Act
            var result = await generator.GenerateEncounterMedicalReportPdfAsync(encounter.Id, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value.Length.Should().BeGreaterThan(500);

            var pdfHeader = Encoding.ASCII.GetString(result.Value.Take(5).ToArray());
            pdfHeader.Should().Be("%PDF-");
        }
    }
}

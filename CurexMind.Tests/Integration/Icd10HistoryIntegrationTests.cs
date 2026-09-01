using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Contracts.MedicalRecords;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class Icd10HistoryIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public Icd10HistoryIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanRetrieveChronologicalIcd10DiagnosisHistory()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var doctorId = CustomWebApplicationFactory.DoctorId;
            var clinicId = CustomWebApplicationFactory.CardiologyClinicId;

            // Create an encounter with ICD-10 diagnosis
            var encounterReq = new CreateClinicalEncounterRequest(
                PatientId: patientId,
                DoctorId: doctorId,
                ClinicId: clinicId,
                ChiefComplaint: "Shortness of breath on mild exertion",
                PrimaryDiagnosisCode: "I50.9",
                PrimaryDiagnosisName: "Heart failure, unspecified"
            );
            var createRes = await doctorClient.PostAsJsonAsync("/api/clinical-encounters", encounterReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);

            // Act
            var res = await doctorClient.GetAsync($"/api/medical-records/patients/{patientId}/diagnoses");

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var diagnoses = await res.Content.ReadFromJsonAsync<List<Icd10DiagnosisHistoryItem>>();
            diagnoses.Should().NotBeNull();
            diagnoses!.Should().Contain(d => d.DiagnosisCode == "I50.9" && d.DiagnosisName == "Heart failure, unspecified");
        }
    }
}

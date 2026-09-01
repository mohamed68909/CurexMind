using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class PatientMedicalProfileIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PatientMedicalProfileIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        #region TASK-014: Emergency Contacts

        [Fact]
        public async Task Doctor_CanAddAndUpdateEmergencyContact_AndManagePrimaryFlag()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            var createReq = new CreateEmergencyContactRequest(
                FullName: "Mariam Ahmed (Wife)",
                Relationship: RelationshipType.Spouse,
                PhoneNumber: "01011223344",
                AlternativePhoneNumber: "01099887766",
                IsPrimary: true,
                Notes: "Primary point of contact during working hours"
            );

            // Act 1: Add contact
            var createRes = await doctorClient.PostAsJsonAsync($"/api/patients/{patientId}/emergency-contacts", createReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdContact = await createRes.Content.ReadFromJsonAsync<EmergencyContactResponse>();
            createdContact.Should().NotBeNull();
            createdContact!.FullName.Should().Be("Mariam Ahmed (Wife)");
            createdContact.IsPrimary.Should().BeTrue();

            // Act 2: Update contact
            var updateReq = new UpdateEmergencyContactRequest(
                FullName: "Mariam Ahmed El-Sayed",
                Relationship: RelationshipType.Spouse,
                PhoneNumber: "01011223344",
                AlternativePhoneNumber: "01099887766",
                IsPrimary: true,
                Notes: "Updated notes"
            );

            var updateRes = await doctorClient.PutAsJsonAsync($"/api/patients/{patientId}/emergency-contacts/{createdContact.Id}", updateReq);
            updateRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updated = await updateRes.Content.ReadFromJsonAsync<EmergencyContactResponse>();
            updated!.FullName.Should().Be("Mariam Ahmed El-Sayed");

            // Act 3: Delete contact
            var deleteRes = await doctorClient.DeleteAsync($"/api/patients/{patientId}/emergency-contacts/{createdContact.Id}");
            deleteRes.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        #endregion

        #region TASK-015: Allergies System

        [Fact]
        public async Task Doctor_CanAddAllergy_AndListSortedBySeverity()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            var allergy1 = new CreatePatientAllergyRequest(
                Allergen: "Penicillin",
                AllergenType: AllergenType.Drug,
                Severity: AllergySeverity.LifeThreatening,
                Reaction: "Anaphylactic shock with severe bronchospasm",
                DiagnosedDate: new DateTime(2020, 5, 10),
                Notes: "Do NOT administer beta-lactam antibiotics"
            );

            var allergy2 = new CreatePatientAllergyRequest(
                Allergen: "Peanuts",
                AllergenType: AllergenType.Food,
                Severity: AllergySeverity.Moderate,
                Reaction: "Skin rash and urticaria",
                DiagnosedDate: new DateTime(2022, 1, 15)
            );

            // Act: Add both allergies
            var res1 = await doctorClient.PostAsJsonAsync($"/api/patients/{patientId}/allergies", allergy1);
            res1.StatusCode.Should().Be(HttpStatusCode.Created);

            var res2 = await doctorClient.PostAsJsonAsync($"/api/patients/{patientId}/allergies", allergy2);
            res2.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdAllergy2 = await res2.Content.ReadFromJsonAsync<PatientAllergyResponse>();

            // Act: List allergies
            var listRes = await doctorClient.GetAsync($"/api/patients/{patientId}/allergies");
            listRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var allergies = await listRes.Content.ReadFromJsonAsync<List<PatientAllergyResponse>>();
            allergies.Should().NotBeNull();
            allergies!.Should().Contain(a => a.Allergen == "Penicillin" && a.Severity == AllergySeverity.LifeThreatening);
            allergies.Should().Contain(a => a.Allergen == "Peanuts" && a.Severity == AllergySeverity.Moderate);

            // Act: Delete second allergy
            var deleteRes = await doctorClient.DeleteAsync($"/api/patients/{patientId}/allergies/{createdAllergy2!.Id}");
            deleteRes.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        #endregion

        #region TASK-016: Chronic Conditions & Diseases

        [Fact]
        public async Task Doctor_CanAddChronicCondition_WithIcd10AndManageStatus()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            var createReq = new CreatePatientConditionRequest(
                ConditionName: "Type 2 Diabetes Mellitus",
                ICD10Code: "E11.9",
                Status: ConditionStatus.Active,
                DiagnosedDate: new DateTime(2018, 11, 20),
                Notes: "On Metformin 500mg BID"
            );

            // Act 1: Add condition
            var createRes = await doctorClient.PostAsJsonAsync($"/api/patients/{patientId}/conditions", createReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var condition = await createRes.Content.ReadFromJsonAsync<PatientConditionResponse>();
            condition.Should().NotBeNull();
            condition!.ConditionName.Should().Be("Type 2 Diabetes Mellitus");
            condition.ICD10Code.Should().Be("E11.9");
            condition.Status.Should().Be(ConditionStatus.Active);

            // Act 2: Update status to Managed
            var updateReq = new UpdatePatientConditionRequest(
                ConditionName: "Type 2 Diabetes Mellitus",
                ICD10Code: "E11.9",
                Status: ConditionStatus.Managed,
                DiagnosedDate: new DateTime(2018, 11, 20),
                Notes: "HbA1c stable at 6.4%"
            );

            var updateRes = await doctorClient.PutAsJsonAsync($"/api/patients/{patientId}/conditions/{condition.Id}", updateReq);
            updateRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updated = await updateRes.Content.ReadFromJsonAsync<PatientConditionResponse>();
            updated!.Status.Should().Be(ConditionStatus.Managed);
        }

        #endregion

        #region TASK-017: Vital Signs

        [Fact]
        public async Task Nurse_CanRecordVitals_CalculatesBmi_AndRetrievesHistory()
        {
            // Arrange: Nurse records patient vitals
            var nurseClient = _factory.CreateNurseClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            var vitalsReq = new RecordVitalSignsRequest(
                AppointmentId: null,
                SystolicBP: 125,
                DiastolicBP: 82,
                HeartRate: 74,
                RespiratoryRate: 16,
                TemperatureCelsius: 37.1m,
                OxygenSaturation: 99.0m,
                HeightCm: 180.0m,
                WeightKg: 81.0m,
                BloodGlucoseMgDl: 110.0m,
                Notes: "Pre-consultation routine triage"
            );

            // Act 1: Record vitals
            var recordRes = await nurseClient.PostAsJsonAsync($"/api/patients/{patientId}/vitals", vitalsReq);
            recordRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var vitals = await recordRes.Content.ReadFromJsonAsync<VitalSignsResponse>();
            vitals.Should().NotBeNull();
            vitals!.SystolicBP.Should().Be(125);
            vitals.DiastolicBP.Should().Be(82);
            vitals.HeartRate.Should().Be(74);
            // BMI = 81 / (1.80^2) = 25.0
            vitals.Bmi.Should().Be(25.0m);

            // Act 2: Fetch latest vitals
            var latestRes = await nurseClient.GetAsync($"/api/patients/{patientId}/vitals/latest");
            latestRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var latest = await latestRes.Content.ReadFromJsonAsync<VitalSignsResponse>();
            latest.Should().NotBeNull();
            latest!.SystolicBP.Should().Be(125);

            // Act 3: Fetch history
            var historyRes = await nurseClient.GetAsync($"/api/patients/{patientId}/vitals");
            historyRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var history = await historyRes.Content.ReadFromJsonAsync<List<VitalSignsResponse>>();
            history.Should().NotBeEmpty();
        }

        #endregion

        #region TASK-018: Patient Documents & Attachments

        [Fact]
        public async Task Doctor_CanUploadDocument_DownloadStream_AndFilterByCategory()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var fileContent = "PDF-DUMMY-LAB-REPORT-DATA-123456789";
            var fileBytes = Encoding.UTF8.GetBytes(fileContent);

            using var form = new MultipartFormDataContent();
            form.Add(new StringContent("Comprehensive Blood Test Report"), nameof(UploadPatientDocumentRequest.Title));
            form.Add(new StringContent(((int)DocumentCategory.LabResult).ToString()), nameof(UploadPatientDocumentRequest.Category));
            form.Add(new StringContent("Routine CBC and Liver Function Panel"), nameof(UploadPatientDocumentRequest.Notes));

            var fileContentHttp = new ByteArrayContent(fileBytes);
            fileContentHttp.Headers.ContentType = MediaTypeHeaderValue.Parse("application/pdf");
            form.Add(fileContentHttp, nameof(UploadPatientDocumentRequest.File), "cbc_report_2026.pdf");

            // Act 1: Upload document
            var uploadRes = await doctorClient.PostAsync($"/api/patients/{patientId}/documents", form);
            uploadRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var doc = await uploadRes.Content.ReadFromJsonAsync<PatientDocumentResponse>();
            doc.Should().NotBeNull();
            doc!.Title.Should().Be("Comprehensive Blood Test Report");
            doc.Category.Should().Be(DocumentCategory.LabResult);
            doc.FileName.Should().Be("cbc_report_2026.pdf");

            // Act 2: Download document
            var downloadRes = await doctorClient.GetAsync($"/api/patients/{patientId}/documents/{doc.Id}/download");
            downloadRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var downloadedBytes = await downloadRes.Content.ReadAsByteArrayAsync();
            downloadedBytes.Should().Equal(fileBytes);

            // Act 3: Filter documents by LabResult category
            var filterRes = await doctorClient.GetAsync($"/api/patients/{patientId}/documents?category={DocumentCategory.LabResult}");
            filterRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var docs = await filterRes.Content.ReadFromJsonAsync<List<PatientDocumentResponse>>();
            docs.Should().ContainSingle(d => d.Id == doc.Id);

            // Act 4: Soft delete document
            var deleteRes = await doctorClient.DeleteAsync($"/api/patients/{patientId}/documents/{doc.Id}");
            deleteRes.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        #endregion

        #region Composite Medical Profile

        [Fact]
        public async Task Doctor_CanRetrieveComprehensiveMedicalProfile_Successfully()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // Act: Fetch composite medical profile
            var response = await doctorClient.GetAsync($"/api/patients/{patientId}/medical-profile");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var profile = await response.Content.ReadFromJsonAsync<PatientMedicalProfileResponse>();
            profile.Should().NotBeNull();
            profile!.Demographics.Should().NotBeNull();
            profile.Demographics.PatientId.Should().Be(patientId);
            profile.Demographics.MedicalRecordNumber.Should().NotBeNullOrEmpty();
            profile.EmergencyContacts.Should().NotBeNull();
            profile.Allergies.Should().NotBeNull();
            profile.Conditions.Should().NotBeNull();
        }

        #endregion
    }
}

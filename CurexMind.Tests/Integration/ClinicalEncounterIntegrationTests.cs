using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ClinicalEncounterIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ClinicalEncounterIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanCreateEncounter_WithSoapNotes_SignOffAndAddAddendum()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;
            var doctorId = CustomWebApplicationFactory.DoctorId;
            var clinicId = CustomWebApplicationFactory.CardiologyClinicId;

            var createReq = new CreateClinicalEncounterRequest(
                PatientId: patientId,
                DoctorId: doctorId,
                ClinicId: clinicId,
                ChiefComplaint: "Severe retrosternal chest pain radiating to left shoulder",
                HistoryOfPresentIllness: "Onset 2 hours ago during moderate physical exertion, accompanied by diaphoresis and mild nausea.",
                PhysicalExamination: "BP 145/90 mmHg, HR 88 bpm, S1/S2 heard, no murmurs. Lungs clear to auscultation bilaterally.",
                DiagnosisNotes: "Acute Coronary Syndrome (Unstable Angina)",
                PrimaryDiagnosisCode: "I20.0",
                PrimaryDiagnosisName: "Unstable angina",
                SoapNote: new SoapNoteDto(
                    Subjective: "Patient reports crushing sub-sternal chest discomfort radiating to jaw and left arm.",
                    Objective: "ECG shows ST-segment depression in leads V4-V6. Troponin I pending.",
                    Assessment: "High clinical suspicion of Acute Coronary Syndrome.",
                    Plan: "1. Aspirin 300mg chewable + Clopidogrel 300mg loading.\n2. Sublingual Nitroglycerin.\n3. Urgent STAT Cardiac Troponin.\n4. Admit to Coronary Care Unit."
                ),
                FollowUpDate: DateTime.UtcNow.AddDays(7),
                FollowUpInstructions: "Return immediately if chest pain recurs or worsens."
            );

            // Act 1: Create Encounter
            var createRes = await doctorClient.PostAsJsonAsync("/api/clinical-encounters", createReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var encounter = await createRes.Content.ReadFromJsonAsync<ClinicalEncounterResponse>();
            encounter.Should().NotBeNull();
            encounter!.ChiefComplaint.Should().Be("Severe retrosternal chest pain radiating to left shoulder");
            encounter.SoapNote.Should().NotBeNull();
            encounter.SoapNote!.Subjective.Should().Contain("crushing sub-sternal chest discomfort");
            encounter.IsSignedOff.Should().BeFalse();

            // Act 2: Sign-Off Encounter
            var signOffReq = new SignOffEncounterRequest(FinalNotes: "Troponin I returned negative (0.01 ng/mL). Patient stabilized in CCU.");
            var signOffRes = await doctorClient.PostAsJsonAsync($"/api/clinical-encounters/{encounter.Id}/sign-off", signOffReq);
            signOffRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var signedOff = await signOffRes.Content.ReadFromJsonAsync<ClinicalEncounterResponse>();
            signedOff!.IsSignedOff.Should().BeTrue();
            signedOff.Status.Should().Be(EncounterStatus.SignedOff);

            // Act 3: Attempt direct edit on signed-off encounter -> Should be rejected with Bad Request
            var updateReq = new UpdateClinicalEncounterRequest(ChiefComplaint: "Attempting to overwrite signed off record");
            var updateRes = await doctorClient.PutAsJsonAsync($"/api/clinical-encounters/{encounter.Id}", updateReq);
            updateRes.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            // Act 4: Post-sign-off physician Addendum
            var addendumReq = new CreateEncounterAddendumRequest(
                Note: "Addendum: 6-hour follow-up ECG shows resolution of ST depression. Patient pain-free."
            );
            var addendumRes = await doctorClient.PostAsJsonAsync($"/api/clinical-encounters/{encounter.Id}/addendums", addendumReq);
            addendumRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var addendum = await addendumRes.Content.ReadFromJsonAsync<EncounterAddendumResponse>();
            addendum.Should().NotBeNull();
            addendum!.Note.Should().Contain("resolution of ST depression");

            // Act 5: Verify encounter includes the addendum
            var fetchRes = await doctorClient.GetAsync($"/api/clinical-encounters/{encounter.Id}");
            fetchRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var refreshed = await fetchRes.Content.ReadFromJsonAsync<ClinicalEncounterResponse>();
            refreshed!.Addendums.Should().ContainSingle(a => a.Note.Contains("resolution of ST depression"));
        }
    }
}

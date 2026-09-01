using CurexMind.API.Contracts.ClinicalTrials;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class TrialAdverseEventAndSaeSafetyIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public TrialAdverseEventAndSaeSafetyIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanReportSeriousAdverseEvent_TriggersExpeditedSafetyAlert()
        {
            // Arrange
            var mgrClient = _factory.CreateManagerClient();
            var docClient = _factory.CreateDoctorClient();
            var doctorId = CustomWebApplicationFactory.DoctorDoctorId;
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Create Trial Protocol
            var protoReq = new CreateProtocolRequest(
                Title: "Phase II Study of Novel Biologic in Moderate-to-Severe Asthma",
                Phase: TrialPhase.PhaseII,
                PrincipalInvestigatorDoctorId: doctorId,
                TargetEnrollment: 50,
                StartDate: DateTime.UtcNow,
                EndDate: DateTime.UtcNow.AddYears(1),
                EligibilityCriteriaJson: "{\"FEV1\": 60}"
            );
            var protoRes = await mgrClient.PostAsJsonAsync("/api/trials/protocols", protoReq);
            var proto = await protoRes.Content.ReadFromJsonAsync<ProtocolResponse>();

            // 2. Add Arm & Enroll Subject
            var armReq = new AddStudyArmRequest("Active Biologic 200mg", "SubQ Biologic", "200mg Q2W");
            await mgrClient.PostAsJsonAsync($"/api/trials/protocols/{proto!.Id}/arms", armReq);

            var enrollReq = new EnrollSubjectRequest(proto.Id, patientId, true);
            var enrollRes = await docClient.PostAsJsonAsync("/api/trials/subjects/enroll", enrollReq);
            var subject = await enrollRes.Content.ReadFromJsonAsync<SubjectEnrollmentResponse>();

            // 3. Report Serious Adverse Event (SAE) — Severe Anaphylaxis requiring hospitalization
            var saeReq = new ReportAdverseEventRequest(
                TrialProtocolId: proto.Id,
                TrialSubjectId: subject!.Id,
                EventDescription: "Acute severe bronchospasm and facial angioedema 45 minutes post-dose. Transferred to ICU.",
                Severity: AdverseEventSeverity.Severe,
                Causality: AdverseEventCausality.Probable,
                IsSeriousAdverseEvent: true
            );

            var saeRes = await docClient.PostAsJsonAsync("/api/trials/adverse-events", saeReq);
            saeRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var sae = await saeRes.Content.ReadFromJsonAsync<AdverseEventResponse>();
            sae.Should().NotBeNull();
            sae!.IsSeriousAdverseEvent.Should().BeTrue();
            sae.SaeExpeditedReported.Should().BeTrue();
            sae.Severity.Should().Be(AdverseEventSeverity.Severe);
            sae.Causality.Should().Be(AdverseEventCausality.Probable);

            // 4. Verify Adverse Events Listing for Protocol
            var listRes = await docClient.GetAsync($"/api/trials/protocols/{proto.Id}/adverse-events");
            listRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var events = await listRes.Content.ReadFromJsonAsync<List<AdverseEventResponse>>();
            events.Should().Contain(e => e.Id == sae.Id && e.SaeExpeditedReported);
        }
    }
}

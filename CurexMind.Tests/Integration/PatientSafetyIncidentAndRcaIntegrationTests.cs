using CurexMind.API.Contracts.Quality;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class PatientSafetyIncidentAndRcaIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public PatientSafetyIncidentAndRcaIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Staff_CanReportIncident_InvestigateRca_AndExecuteCapa()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();
            var mgrClient = _factory.CreateManagerClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Report Near-Miss Medication Incident
            var incReq = new ReportSafetyIncidentRequest(
                Category: IncidentCategory.MedicationError,
                Severity: IncidentSeverity.NearMiss,
                Location: "Inpatient Ward 3A, Bed 12",
                PatientId: patientId,
                Description: "Insulin glargine (20 units) almost administered instead of Insulin lispro due to look-alike packaging in ward refrigerator.",
                ImmediateActionTaken: "Primary nurse performed barcode 5-rights double check, intercepted discrepancy before administration, and segregated insulin pens.",
                IsSentinelEvent: false
            );

            var incRes = await nurseClient.PostAsJsonAsync("/api/quality/incidents", incReq);
            incRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var incident = await incRes.Content.ReadFromJsonAsync<SafetyIncidentResponse>();
            incident.Should().NotBeNull();
            incident!.IncidentNumber.Should().StartWith("INC-");
            incident.Status.Should().Be(IncidentStatus.Reported);

            // 2. Quality Manager documents Root Cause Analysis (RCA)
            var rcaReq = new AddRcaRequest(
                Methodology: "5-Whys Analysis & Swiss Cheese Model",
                PrimaryRootCause: "Look-Alike / Sound-Alike (LASA) insulin vials stored adjacent to each other without tall-man lettering in ward medication refrigerator.",
                ContributingFactors: "High nursing shift workload, inadequate visual LASA auxiliary warning labels."
            );

            var rcaRes = await mgrClient.PostAsJsonAsync($"/api/quality/incidents/{incident.Id}/rca", rcaReq);
            rcaRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var rca = await rcaRes.Content.ReadFromJsonAsync<IncidentRcaResponse>();
            rca.Should().NotBeNull();
            rca!.PrimaryRootCause.Should().Contain("Look-Alike");

            // 3. Assign Corrective & Preventive Action (CAPA)
            var capaReq = new AddCapaRequest(
                ActionDescription: "Implement distinct color-coded bin dividers and Tall-Man lettering labels (e.g. NovoLOG vs LANTUS) in all ward medication refrigerators.",
                TargetCompletionDate: DateTime.UtcNow.AddDays(7),
                ResponsiblePersonName: "Pharm. Sarah Nabil (Head of Pharmacy Quality)"
            );

            var capaRes = await mgrClient.PostAsJsonAsync($"/api/quality/incidents/{incident.Id}/capa", capaReq);
            capaRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var capa = await capaRes.Content.ReadFromJsonAsync<IncidentCapaResponse>();
            capa.Should().NotBeNull();
            capa!.IsImplemented.Should().BeFalse();

            // 4. Implement CAPA
            var implReq = new ImplementCapaRequest(
                VerificationNotes: "Color-coded dividers installed across all 8 ward medication rooms. Pharmacy audit verified 100% compliance."
            );

            var implRes = await mgrClient.PostAsJsonAsync($"/api/quality/capa/{capa.Id}/implement", implReq);
            implRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var implCapa = await implRes.Content.ReadFromJsonAsync<IncidentCapaResponse>();
            implCapa.Should().NotBeNull();
            implCapa!.IsImplemented.Should().BeTrue();
            implCapa.VerificationNotes.Should().Contain("Color-coded dividers installed");

            // 5. Verify Incident Status is updated to CapaImplemented
            var verifyIncRes = await mgrClient.GetAsync($"/api/quality/incidents/{incident.Id}");
            var verifyInc = await verifyIncRes.Content.ReadFromJsonAsync<SafetyIncidentResponse>();
            verifyInc.Should().NotBeNull();
            verifyInc!.Status.Should().Be(IncidentStatus.CapaImplemented);
        }
    }
}

using CurexMind.API.Contracts.EMR;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class SbarClinicalHandoverAndExportIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public SbarClinicalHandoverAndExportIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndNurse_CanCreateSbarHandover_AndExportLongitudinalDossier()
        {
            // Arrange
            var docClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Create SBAR Shift Handover Note
            var sbarReq = new CreateSbarHandoverRequest(
                ReceivingStaffUserId: null,
                Situation: "58yo male admitted with acute non-ST elevation myocardial infarction (NSTEMI). Post coronary angiogram with DES to LAD.",
                Background: "Known history of Type 2 Diabetes and Hypertension for 5 years.",
                Assessment: "Patient currently pain-free, hemodynamically stable on dual antiplatelet therapy. Right groin access site clean without hematoma.",
                Recommendation: "Maintain continuous telemetry, repeat ECG and Troponin at 06:00, ensure bed rest until 20:00."
            );

            var sbarRes = await docClient.PostAsJsonAsync($"/api/emr/patients/{patientId}/handovers/sbar", sbarReq);
            sbarRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var sbar = await sbarRes.Content.ReadFromJsonAsync<ClinicalHandoverSbarResponse>();
            sbar.Should().NotBeNull();
            sbar!.Situation.Should().Contain("NSTEMI");
            sbar.Recommendation.Should().Contain("telemetry");

            // 2. Export Cumulative Longitudinal Health Dossier
            var expRes = await docClient.GetAsync($"/api/emr/patients/{patientId}/longitudinal-record/export");
            expRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var dossier = await expRes.Content.ReadFromJsonAsync<LongitudinalRecordPrintResponse>();
            dossier.Should().NotBeNull();
            dossier!.PatientId.Should().Be(patientId);
            dossier.PrintableHtmlDossier.Should().Contain("Longitudinal Patient Health Dossier");
            dossier.PrintableHtmlDossier.Should().Contain("CurexMind Specialized Medical Center");
        }
    }
}

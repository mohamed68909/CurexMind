using CurexMind.API.Contracts.Radiology;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class RadiologyAddendumAndCriticalAlertIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public RadiologyAddendumAndCriticalAlertIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task RadiologistAndPhysician_CanTriggerCriticalAlertAppendAddendumAndAcknowledge()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var studyId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var study = new RadiologyStudy
                {
                    Id = studyId,
                    AccessionNumber = $"RAD-{DateTime.UtcNow:yyyyMM}-11001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    ModalityType = ModalityType.CT,
                    StudyDescription = "CT Angiography of Chest and Thoracic Aorta",
                    Status = RadiologyStudyStatus.Acquired
                };
                db.RadiologyStudies.Add(study);
                await db.SaveChangesAsync();
            }

            // 1. Submit report with CRITICAL FINDING (Acute Stanford Type A Aortic Dissection)
            var reportReq = new CreateRadiologyReportRequest(
                ClinicalIndication: "Sudden tearing chest pain radiating to back in 60-year-old male.",
                Technique: "Helical CTA with ECG gating from thoracic inlet through celiac axis.",
                ComparisonStudy: "None",
                Findings: "Intimal flap seen originating in the ascending aorta 1.5 cm above sinotubular junction extending through aortic arch into descending thoracic aorta.",
                Impression: "Acute Stanford Type A Thoracic Aortic Dissection with pericardial effusion.",
                RadsClassificationType: RadsClassificationType.None,
                IsCriticalFinding: true,
                CriticalFindingDescription: "Acute Stanford Type A Aortic Dissection involving ascending aorta - surgical emergency."
            );

            var reportRes = await doctorClient.PostAsJsonAsync($"/api/radiology/studies/{studyId}/report", reportReq);
            reportRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var report = await reportRes.Content.ReadFromJsonAsync<RadiologyReportResponse>();
            report.Should().NotBeNull();
            report!.IsCriticalFinding.Should().BeTrue();

            // 2. Append signed addendum to the report
            var addendumReq = new AddRadiologyAddendumRequest(
                AddendumText: "Addendum: Verbal notification given directly to Dr. Smith in Emergency Department at 11:20 UTC. Cardiothoracic surgery on-call notified."
            );

            var addendumRes = await doctorClient.PostAsJsonAsync($"/api/radiology/reports/{report.Id}/addendum", addendumReq);
            addendumRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var addendum = await addendumRes.Content.ReadFromJsonAsync<RadiologyReportAddendumResponse>();
            addendum.Should().NotBeNull();
            addendum!.AddendumText.Should().Contain("Cardiothoracic surgery on-call notified");

            // 3. Attending Physician acknowledges critical alert
            var ackReq = new AcknowledgeCriticalImagingAlertRequest(
                AcknowledgeNotes: "Verbal communication received from radiologist at 11:20 UTC. Patient prepared for emergency OR transfer."
            );

            var ackRes = await doctorClient.PostAsJsonAsync($"/api/radiology/studies/{studyId}/acknowledge-critical", ackReq);
            ackRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var ackAlert = await ackRes.Content.ReadFromJsonAsync<RadiologyCriticalAlertResponse>();
            ackAlert.Should().NotBeNull();
            ackAlert!.CriticalFinding.Should().Contain("Stanford Type A");
            ackAlert.AcknowledgedAt.Should().NotBeNull();
        }
    }
}

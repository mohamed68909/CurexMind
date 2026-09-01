using CurexMind.API.Contracts.Laboratory;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class LabSpecimenCollectionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public LabSpecimenCollectionIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task PhlebotomistAndLabTech_CanCollectReceiveAndRejectSpecimen()
        {
            // Arrange
            var labClient = _factory.CreateLabTechnicianClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Collect Specimen (Whole Blood in EDTA Lavender tube)
            var collectReq = new CollectSpecimenRequest(
                PatientId: patientId,
                DiagnosticOrderId: null,
                SpecimenType: SpecimenType.WholeBlood,
                CollectionTube: "EDTA K2 (Lavender)",
                Notes: "Routine morning phlebotomy draw"
            );

            var collectRes = await labClient.PostAsJsonAsync("/api/lab/specimens/collect", collectReq);
            collectRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var specimen = await collectRes.Content.ReadFromJsonAsync<LabSpecimenResponse>();
            specimen.Should().NotBeNull();
            specimen!.AccessionNumber.Should().StartWith("LAB-");
            specimen.Status.Should().Be(SpecimenStatus.Collected);
            specimen.PrintableBarcodeSlip.Should().Contain(specimen.AccessionNumber);

            // 2. Receive Specimen in Lab
            var receiveRes = await labClient.PostAsync($"/api/lab/specimens/{specimen.Id}/receive", null);
            receiveRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var receivedSpecimen = await receiveRes.Content.ReadFromJsonAsync<LabSpecimenResponse>();
            receivedSpecimen!.Status.Should().Be(SpecimenStatus.ReceivedInLab);

            // 3. Query Worklist
            var worklistRes = await labClient.GetAsync("/api/lab/specimens/worklist?status=ReceivedInLab");
            worklistRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var worklist = await worklistRes.Content.ReadFromJsonAsync<List<LabSpecimenResponse>>();
            worklist.Should().NotBeNull();
            worklist!.Should().Contain(s => s.Id == specimen.Id);

            // 4. Test Specimen Quality Rejection on another sample (e.g. Hemolyzed sample)
            var collectReq2 = new CollectSpecimenRequest(
                PatientId: patientId,
                DiagnosticOrderId: null,
                SpecimenType: SpecimenType.Serum,
                CollectionTube: "SST Gel (Gold)"
            );
            var collectRes2 = await labClient.PostAsJsonAsync("/api/lab/specimens/collect", collectReq2);
            var specimen2 = await collectRes2.Content.ReadFromJsonAsync<LabSpecimenResponse>();

            var rejectReq = new RejectSpecimenRequest(
                RejectionReason: SpecimenRejectionReason.Hemolyzed,
                RejectionNotes: "Gross hemolysis (4+) observed upon centrifugation. Recollection requested."
            );
            var rejectRes = await labClient.PostAsJsonAsync($"/api/lab/specimens/{specimen2!.Id}/reject", rejectReq);
            rejectRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var rejectedSpecimen = await rejectRes.Content.ReadFromJsonAsync<LabSpecimenResponse>();
            rejectedSpecimen!.Status.Should().Be(SpecimenStatus.Rejected);
            rejectedSpecimen.RejectionReason.Should().Be(SpecimenRejectionReason.Hemolyzed);
        }
    }
}

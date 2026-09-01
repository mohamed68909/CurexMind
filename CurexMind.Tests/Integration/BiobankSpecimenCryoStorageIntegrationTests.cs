using CurexMind.API.Contracts.ClinicalTrials;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class BiobankSpecimenCryoStorageIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public BiobankSpecimenCryoStorageIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task LabTechnician_CanRegisterCryoSample_LookupByBarcode_AndCheckoutForAnalysis()
        {
            // Arrange
            var labClient = _factory.CreateLabTechnicianClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Register $-80^\circ\text{C}$ Serum Biobank Sample
            var sampleReq = new RegisterBioSpecimenRequest(
                PatientId: patientId,
                TrialSubjectId: null,
                SpecimenType: BioSpecimenType.Serum,
                VolumeMl: 2.5m,
                FreezerIdentifier: "ULTRA-FREEZER-02",
                RackNumber: "RACK-04",
                BoxNumber: "BOX-A",
                GridCoordinate: "D7",
                StorageTemperatureCelsius: -80.0m
            );

            var sampleRes = await labClient.PostAsJsonAsync("/api/biobank/samples", sampleReq);
            sampleRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var sample = await sampleRes.Content.ReadFromJsonAsync<BioSpecimenResponse>();
            sample.Should().NotBeNull();
            sample!.SpecimenBarcode.Should().StartWith("BIO-");
            sample.Status.Should().Be(BioSpecimenStatus.Stored);
            sample.StorageTemperatureCelsius.Should().Be(-80.0m);
            sample.FreezerIdentifier.Should().Be("ULTRA-FREEZER-02");

            // 2. Lookup Bio-Specimen by Barcode
            var getRes = await labClient.GetAsync($"/api/biobank/samples/{sample.SpecimenBarcode}");
            getRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var found = await getRes.Content.ReadFromJsonAsync<BioSpecimenResponse>();
            found.Should().NotBeNull();
            found!.Id.Should().Be(sample.Id);

            // 3. Checkout Specimen for Genomic Sequencing Assay
            var checkoutReq = new CheckoutBioSpecimenRequest("Withdrawn for Next-Generation Sequencing (NGS) Genomic Analysis");
            var checkoutRes = await labClient.PostAsJsonAsync($"/api/biobank/samples/{sample.Id}/checkout", checkoutReq);
            checkoutRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var checkedOut = await checkoutRes.Content.ReadFromJsonAsync<BioSpecimenResponse>();
            checkedOut.Should().NotBeNull();
            checkedOut!.Status.Should().Be(BioSpecimenStatus.CheckedOut);
            checkedOut.CheckoutReason.Should().Contain("Next-Generation Sequencing");
            checkedOut.CheckedOutAt.Should().NotBeNull();
        }
    }
}

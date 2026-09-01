using CurexMind.API.Contracts.MedicalRecords;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class MedicalRecordExportIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public MedicalRecordExportIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanExportMedicalRecord_InJsonAndHtmlFormats()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // Act 1: Export as JSON
            var jsonRes = await doctorClient.GetAsync($"/api/medical-records/patients/{patientId}/export?format=JSON");
            jsonRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var jsonExport = await jsonRes.Content.ReadFromJsonAsync<MedicalRecordExportResponse>();
            jsonExport.Should().NotBeNull();
            jsonExport!.ExportFormat.Should().Be("JSON");
            jsonExport.Content.Should().Contain("MedicalRecordNumber");

            // Act 2: Export as HTML
            var htmlRes = await doctorClient.GetAsync($"/api/medical-records/patients/{patientId}/export?format=HTML");
            htmlRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var htmlExport = await htmlRes.Content.ReadFromJsonAsync<MedicalRecordExportResponse>();
            htmlExport.Should().NotBeNull();
            htmlExport!.ExportFormat.Should().Be("HTML");
            htmlExport.Content.Should().Contain("CurexMind Medical Center");
            htmlExport.Content.Should().Contain("Official Electronic Medical Record");
        }
    }
}

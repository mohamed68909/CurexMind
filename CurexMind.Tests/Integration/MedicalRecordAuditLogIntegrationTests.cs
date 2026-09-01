using CurexMind.API.Contracts.MedicalRecords;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class MedicalRecordAuditLogIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public MedicalRecordAuditLogIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Manager_CanQueryAccessAuditLogs_GeneratedOnEhrAccess()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var managerClient = _factory.CreateManagerClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Doctor accesses unified EHR
            var ehrRes = await doctorClient.GetAsync($"/api/medical-records/patients/{patientId}/unified-ehr");
            ehrRes.StatusCode.Should().Be(HttpStatusCode.OK);

            // 2. Manager queries audit logs
            var auditRes = await managerClient.GetAsync($"/api/medical-records/patients/{patientId}/audit-logs");

            // Assert
            auditRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var logs = await auditRes.Content.ReadFromJsonAsync<List<MedicalRecordAuditLogResponse>>();
            logs.Should().NotBeNull();
            logs!.Should().NotBeEmpty();
            logs.Should().Contain(l => l.Action == "ViewedUnifiedEHR");
        }
    }
}

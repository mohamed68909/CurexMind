using CurexMind.API.Contracts.Quality;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ClinicalQualityAuditAndKpiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ClinicalQualityAuditAndKpiIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task QualityOfficer_CanRecordClinicalAudit_AndComputeCompliancePercentage()
        {
            // Arrange
            var mgrClient = _factory.CreateManagerClient();

            // Act: Record Hand Hygiene Compliance Audit (48 compliant out of 50 observations = 96.0%)
            var auditReq = new CreateQualityAuditRequest(
                AuditType: QualityAuditType.HandHygieneCompliance,
                DepartmentLocation: "Surgical Intensive Care Unit (SICU)",
                TotalObservationsCount: 50,
                CompliantObservationsCount: 48,
                FindingsAndRecommendations: "High compliance observed across all WHO 5 moments of hand hygiene. Alcohol rub dispensers well-stocked at all bed stations."
            );

            var res = await mgrClient.PostAsJsonAsync("/api/quality/audits", auditReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var audit = await res.Content.ReadFromJsonAsync<QualityAuditResponse>();
            audit.Should().NotBeNull();
            audit!.AuditType.Should().Be(QualityAuditType.HandHygieneCompliance);
            audit.TotalObservationsCount.Should().Be(50);
            audit.CompliantObservationsCount.Should().Be(48);
            audit.CompliancePercentage.Should().Be(96.00m);
            audit.FindingsAndRecommendations.Should().Contain("WHO 5 moments");
        }
    }
}

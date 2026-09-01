using CurexMind.API.Contracts.EMR;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ClinicalProblemListAndAllergyIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ClinicalProblemListAndAllergyIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanManageActiveAndResolvedProblems()
        {
            // Arrange
            var docClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // 1. Add Active Problem: Type 2 Diabetes (E11.9)
            var probReq1 = new CreateClinicalProblemRequest(
                Icd10Code: "E11.9",
                Description: "Type 2 diabetes mellitus without complications",
                Status: ProblemStatus.Active,
                DiagnosingDoctorId: CustomWebApplicationFactory.DoctorDoctorId,
                DiagnosedDate: DateTime.UtcNow.AddYears(-2),
                ClinicalNotes: "Managed with Metformin 1000mg BID."
            );

            var probRes1 = await docClient.PostAsJsonAsync($"/api/emr/patients/{patientId}/problems", probReq1);
            probRes1.StatusCode.Should().Be(HttpStatusCode.Created);
            var prob1 = await probRes1.Content.ReadFromJsonAsync<ClinicalProblemResponse>();
            prob1.Should().NotBeNull();
            prob1!.Icd10Code.Should().Be("E11.9");
            prob1.Status.Should().Be(ProblemStatus.Active);

            // 2. Add Acute Problem: Acute Bronchitis (J20.9)
            var probReq2 = new CreateClinicalProblemRequest(
                Icd10Code: "J20.9",
                Description: "Acute bronchitis, unspecified",
                Status: ProblemStatus.Active,
                DiagnosingDoctorId: CustomWebApplicationFactory.DoctorDoctorId,
                DiagnosedDate: DateTime.UtcNow.AddDays(-14),
                ClinicalNotes: "Productive cough and wheeze."
            );

            var probRes2 = await docClient.PostAsJsonAsync($"/api/emr/patients/{patientId}/problems", probReq2);
            probRes2.StatusCode.Should().Be(HttpStatusCode.Created);
            var prob2 = await probRes2.Content.ReadFromJsonAsync<ClinicalProblemResponse>();

            // 3. Resolve Acute Bronchitis
            var resolveReq = new ResolveClinicalProblemRequest(
                ClinicalNotes: "Symptoms fully resolved following course of Azithromycin."
            );

            var resRes = await docClient.PutAsJsonAsync($"/api/emr/problems/{prob2!.Id}/resolve", resolveReq);
            resRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var resolvedProb = await resRes.Content.ReadFromJsonAsync<ClinicalProblemResponse>();
            resolvedProb.Should().NotBeNull();
            resolvedProb!.Status.Should().Be(ProblemStatus.Resolved);
            resolvedProb.ResolvedDate.Should().NotBeNull();
        }
    }
}

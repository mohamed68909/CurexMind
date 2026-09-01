using CurexMind.API.Contracts.EMR;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class ChronicCareManagementIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ChronicCareManagementIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanCreateAndQueryChronicCarePlan()
        {
            // Arrange
            var docClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // Act: Create Chronic Care Plan for Hypertension & T2DM
            var carePlanReq = new CreateChronicCarePlanRequest(
                Condition: ChronicCareCondition.Hypertension,
                PrimaryDoctorId: CustomWebApplicationFactory.DoctorDoctorId,
                TargetBiometricGoals: "Target SBP < 130 mmHg, DBP < 80 mmHg, Sodium < 2g/day",
                ReviewFrequencyMonths: 3,
                ActionPlanNotes: "Titrate Amlodipine to 10mg OD. Schedule 24h ambulatory BP monitor and annual renal panel."
            );

            var res = await docClient.PostAsJsonAsync($"/api/emr/patients/{patientId}/care-plans", carePlanReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var plan = await res.Content.ReadFromJsonAsync<ChronicCarePlanResponse>();
            plan.Should().NotBeNull();
            plan!.Condition.Should().Be(ChronicCareCondition.Hypertension);
            plan.ReviewFrequencyMonths.Should().Be(3);
            plan.IsActive.Should().BeTrue();
            plan.NextReviewDate.Should().BeAfter(DateTime.UtcNow.AddMonths(2));
        }
    }
}

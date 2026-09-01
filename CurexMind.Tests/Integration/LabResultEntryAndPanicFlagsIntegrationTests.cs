using CurexMind.API.Contracts.Laboratory;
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
    public class LabResultEntryAndPanicFlagsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public LabResultEntryAndPanicFlagsIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task LabTech_CanEnterMultiParameterResults_WithAutomatedPanicAndAbnormalFlags()
        {
            // Arrange
            var labClient = _factory.CreateLabTechnicianClient();
            var specimenId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var specimen = new LabSpecimen
                {
                    Id = specimenId,
                    AccessionNumber = $"LAB-{DateTime.UtcNow:yyyyMM}-88001",
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    SpecimenType = SpecimenType.Serum,
                    CollectionTube = "SST Gel (Gold)",
                    CollectedAt = DateTime.UtcNow,
                    Status = SpecimenStatus.ReceivedInLab
                };
                db.LabSpecimens.Add(specimen);
                await db.SaveChangesAsync();
            }

            var batchReq = new BatchEnterLabResultsRequest(
                Parameters: new List<EnterLabParameterResultRequest>
                {
                    // Parameter 1: Potassium (Critical Panic High: 6.8 mmol/L vs Critical High 6.0)
                    new(
                        DiagnosticOrderItemId: null,
                        ParameterCode: "K",
                        ParameterName: "Serum Potassium",
                        NumericValue: 6.8m,
                        TextValue: null,
                        Unit: "mmol/L",
                        ReferenceRangeLow: 3.5m,
                        ReferenceRangeHigh: 5.1m,
                        CriticalLow: 2.8m,
                        CriticalHigh: 6.0m
                    ),
                    // Parameter 2: Sodium (Normal: 140 mmol/L)
                    new(
                        DiagnosticOrderItemId: null,
                        ParameterCode: "NA",
                        ParameterName: "Serum Sodium",
                        NumericValue: 140m,
                        TextValue: null,
                        Unit: "mmol/L",
                        ReferenceRangeLow: 135m,
                        ReferenceRangeHigh: 145m,
                        CriticalLow: 120m,
                        CriticalHigh: 160m
                    ),
                    // Parameter 3: Fasting Glucose (Abnormal High: 185 mg/dL vs High 100)
                    new(
                        DiagnosticOrderItemId: null,
                        ParameterCode: "GLUC",
                        ParameterName: "Fasting Blood Glucose",
                        NumericValue: 185m,
                        TextValue: null,
                        Unit: "mg/dL",
                        ReferenceRangeLow: 70m,
                        ReferenceRangeHigh: 99m,
                        CriticalLow: 45m,
                        CriticalHigh: 450m
                    )
                }
            );

            // Act: Enter batch results
            var res = await labClient.PostAsJsonAsync($"/api/lab/specimens/{specimenId}/results", batchReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var results = await res.Content.ReadFromJsonAsync<List<LabTestParameterResultResponse>>();
            results.Should().NotBeNull();
            results!.Count.Should().Be(3);

            var kResult = results.First(r => r.ParameterCode == "K");
            kResult.Flag.Should().Be(ResultFlag.CriticalPanicHigh);

            var naResult = results.First(r => r.ParameterCode == "NA");
            naResult.Flag.Should().Be(ResultFlag.Normal);

            var glucResult = results.First(r => r.ParameterCode == "GLUC");
            glucResult.Flag.Should().Be(ResultFlag.AbnormalHigh);
        }
    }
}

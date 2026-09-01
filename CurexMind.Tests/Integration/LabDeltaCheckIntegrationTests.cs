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
    public class LabDeltaCheckIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public LabDeltaCheckIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task LabEngine_AutomaticallyPerformsDeltaCheckAgainstHistoricalBaseline()
        {
            // Arrange
            var labClient = _factory.CreateLabTechnicianClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            var oldSpecimenId = Guid.NewGuid();
            var newSpecimenId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Historical Specimen (3 days ago with normal Creatinine = 1.0 mg/dL)
                var oldSpecimen = new LabSpecimen
                {
                    Id = oldSpecimenId,
                    AccessionNumber = $"LAB-{DateTime.UtcNow:yyyyMM}-77001",
                    PatientId = patientId,
                    SpecimenType = SpecimenType.Serum,
                    CollectionTube = "SST Gel (Gold)",
                    CollectedAt = DateTime.UtcNow.AddDays(-3),
                    Status = SpecimenStatus.Completed
                };
                db.LabSpecimens.Add(oldSpecimen);

                var oldResult = new LabTestParameterResult
                {
                    Id = Guid.NewGuid(),
                    LabSpecimenId = oldSpecimenId,
                    ParameterCode = "CREAT",
                    ParameterName = "Serum Creatinine",
                    NumericValue = 1.0m,
                    Unit = "mg/dL",
                    ReferenceRangeLow = 0.7m,
                    ReferenceRangeHigh = 1.3m,
                    Flag = ResultFlag.Normal,
                    PerformedAt = DateTime.UtcNow.AddDays(-3)
                };
                db.LabTestParameterResults.Add(oldResult);

                // Current Specimen (Today)
                var newSpecimen = new LabSpecimen
                {
                    Id = newSpecimenId,
                    AccessionNumber = $"LAB-{DateTime.UtcNow:yyyyMM}-77002",
                    PatientId = patientId,
                    SpecimenType = SpecimenType.Serum,
                    CollectionTube = "SST Gel (Gold)",
                    CollectedAt = DateTime.UtcNow,
                    Status = SpecimenStatus.ReceivedInLab
                };
                db.LabSpecimens.Add(newSpecimen);

                await db.SaveChangesAsync();
            }

            // Act: Enter acute jump in Creatinine to 2.8 mg/dL (+180% change from 1.0)
            var batchReq = new BatchEnterLabResultsRequest(
                Parameters: new List<EnterLabParameterResultRequest>
                {
                    new(
                        DiagnosticOrderItemId: null,
                        ParameterCode: "CREAT",
                        ParameterName: "Serum Creatinine",
                        NumericValue: 2.8m,
                        TextValue: null,
                        Unit: "mg/dL",
                        ReferenceRangeLow: 0.7m,
                        ReferenceRangeHigh: 1.3m,
                        CriticalLow: null,
                        CriticalHigh: 5.0m
                    )
                }
            );

            var res = await labClient.PostAsJsonAsync($"/api/lab/specimens/{newSpecimenId}/results", batchReq);

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.Created);
            var results = await res.Content.ReadFromJsonAsync<List<LabTestParameterResultResponse>>();
            results.Should().NotBeNull();

            var creatResult = results!.First(r => r.ParameterCode == "CREAT");
            creatResult.PreviousValue.Should().Be(1.0m);
            creatResult.DeltaChangePercent.Should().Be(180.0);
            creatResult.IsDeltaFlagged.Should().BeTrue(); // Delta flag triggered (acute surge >= 50%)
        }
    }
}

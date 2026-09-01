using CurexMind.API.Contracts.EMR;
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
    public class LongitudinalHealthRecordTimelineIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public LongitudinalHealthRecordTimelineIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanQueryConsolidatedLongitudinalTimeline()
        {
            // Arrange
            var docClient = _factory.CreateDoctorClient();
            var patientId = CustomWebApplicationFactory.PatientAPatientId;

            // Seed an encounter, a vital signs record, and a radiology study
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var encounter = new ClinicalEncounter
                {
                    Id = Guid.NewGuid(),
                    PatientId = patientId,
                    DoctorId = CustomWebApplicationFactory.DoctorDoctorId,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    EncounterDate = DateTime.UtcNow.AddDays(-5),
                    Status = EncounterStatus.SignedOff,
                    ChiefComplaint = "Chronic fatigue and recurrent headaches",
                    PrimaryDiagnosisName = "Secondary Hypertension",
                    PrimaryDiagnosisCode = "I15.9",
                    DiagnosisNotes = "Advised 24h ambulatory BP monitor."
                };
                db.ClinicalEncounters.Add(encounter);

                var vitals = new VitalSigns
                {
                    Id = Guid.NewGuid(),
                    PatientId = patientId,
                    RecordedAt = DateTime.UtcNow.AddDays(-5),
                    SystolicBP = 145,
                    DiastolicBP = 92,
                    HeartRate = 78,
                    TemperatureCelsius = 36.8m,
                    RespiratoryRate = 16,
                    OxygenSaturation = 98,
                    HeightCm = 175,
                    WeightKg = 82
                };
                db.VitalSignsRecords.Add(vitals);

                await db.SaveChangesAsync();
            }

            // Act: Query timeline
            var res = await docClient.GetAsync($"/api/emr/patients/{patientId}/timeline");

            // Assert
            res.StatusCode.Should().Be(HttpStatusCode.OK);
            var timeline = await res.Content.ReadFromJsonAsync<LongitudinalPatientTimelineResponse>();
            timeline.Should().NotBeNull();
            timeline!.PatientId.Should().Be(patientId);
            timeline.TimelineEvents.Should().NotBeEmpty();
            timeline.TimelineEvents.Should().Contain(e => e.EventType == TimelineEventType.ClinicalEncounter);
            timeline.TimelineEvents.Should().Contain(e => e.EventType == TimelineEventType.VitalSignsRecorded);
        }
    }
}

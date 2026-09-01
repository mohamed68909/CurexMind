using CurexMind.API.Contracts.Inpatient;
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
    public class InpatientCareRoundsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public InpatientCareRoundsIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Nurse_CanRecordCareRoundNotes_AndDoctorCanQueryCareHistory()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();
            var doctorClient = _factory.CreateDoctorClient();

            // Create a dedicated active stay for test
            var stayId = Guid.NewGuid();
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var stay = new Stay
                {
                    Id = stayId,
                    PatientId = CustomWebApplicationFactory.PatientBPatientId,
                    Department = "Cardiology Ward",
                    RoomNumber = "301",
                    BedNumber = "Bed-B",
                    Status = StayStatus.Active,
                    StartDate = DateTime.UtcNow,
                    EstimatedStayDays = 3,
                    AdmissionDiagnosis = "Post-PCI Monitoring"
                };
                db.Stays.Add(stay);
                await db.SaveChangesAsync();
            }

            var noteReq = new CreateInpatientRoundNoteRequest(
                ShiftName: "Morning Shift",
                PainScore: 2,
                DietStatus: "Low-Sodium Diabetic",
                MobilityStatus: "Ambulate with 1 assist",
                IvLinesCatheters: "Left forearm saline lock intact, no erythema",
                ProgressNotes: "Patient resting comfortably, vitals stable, chest pain free overnight."
            );

            // Act 1: Nurse records care round note
            var createRes = await nurseClient.PostAsJsonAsync($"/api/inpatient/stays/{stayId}/care-rounds", noteReq);

            // Assert 1
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var note = await createRes.Content.ReadFromJsonAsync<InpatientRoundNoteResponse>();
            note.Should().NotBeNull();
            note!.StayId.Should().Be(stayId);
            note.PainScore.Should().Be(2);

            // Act 2: Doctor queries care history
            var getRes = await doctorClient.GetAsync($"/api/inpatient/stays/{stayId}/care-rounds");
            getRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var notes = await getRes.Content.ReadFromJsonAsync<List<InpatientRoundNoteResponse>>();
            notes.Should().NotBeNull();
            notes!.Should().Contain(n => n.Id == note.Id && n.ShiftName == "Morning Shift");
        }
    }
}

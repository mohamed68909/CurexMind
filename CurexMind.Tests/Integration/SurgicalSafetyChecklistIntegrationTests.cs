using CurexMind.API.Contracts.Surgery;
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
    public class SurgicalSafetyChecklistIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public SurgicalSafetyChecklistIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Nurse_CanExecuteWhoThreePhaseSurgicalSafetyChecklist()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();
            var surgeryId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var booking = new SurgeryBooking
                {
                    Id = surgeryId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    RoomId = CustomWebApplicationFactory.OrTheaterRoomId,
                    LeadSurgeonId = CustomWebApplicationFactory.DoctorId,
                    ScheduledStartTime = DateTime.UtcNow.AddDays(1),
                    ScheduledEndTime = DateTime.UtcNow.AddDays(1).AddHours(2),
                    ProcedureName = "Total Knee Arthroplasty",
                    Status = SurgeryStatus.PreOpChecked
                };
                db.SurgeryBookings.Add(booking);
                await db.SaveChangesAsync();
            }

            // Phase 1: Sign-In
            var signInReq = new ExecuteSignInChecklistRequest("Patient identity confirmed, surgical site marked, pulse oximeter functioning.");
            var signInRes = await nurseClient.PostAsJsonAsync($"/api/surgeries/{surgeryId}/safety-checklist/sign-in", signInReq);
            signInRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var checklist1 = await signInRes.Content.ReadFromJsonAsync<SurgicalSafetyChecklistResponse>();
            checklist1!.SignInCompleted.Should().BeTrue();

            // Phase 2: Time-Out (with antibiotic prophylaxis)
            var timeOutReq = new ExecuteTimeOutChecklistRequest(AntibioticProphylaxisGiven: true, Notes: "All team members introduced by name and role. Cefazolin 2g IV given 30 mins prior.");
            var timeOutRes = await nurseClient.PostAsJsonAsync($"/api/surgeries/{surgeryId}/safety-checklist/time-out", timeOutReq);
            timeOutRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var checklist2 = await timeOutRes.Content.ReadFromJsonAsync<SurgicalSafetyChecklistResponse>();
            checklist2!.TimeOutCompleted.Should().BeTrue();
            checklist2.AntibioticProphylaxisGiven.Should().BeTrue();

            // Phase 3: Sign-Out (with needle/sponge counts and specimen labeling)
            var signOutReq = new ExecuteSignOutChecklistRequest(SpongesNeedleCountsCorrect: true, SpecimensLabeled: true, Notes: "Counts confirmed correct by scrub and circulating nurse. Specimen sent to pathology.");
            var signOutRes = await nurseClient.PostAsJsonAsync($"/api/surgeries/{surgeryId}/safety-checklist/sign-out", signOutReq);
            signOutRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var checklist3 = await signOutRes.Content.ReadFromJsonAsync<SurgicalSafetyChecklistResponse>();
            checklist3!.SignOutCompleted.Should().BeTrue();
            checklist3.SpongesNeedleCountsCorrect.Should().BeTrue();
        }
    }
}

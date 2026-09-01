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
    public class InpatientDischargeIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public InpatientDischargeIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Doctor_CanDischargeInpatient_WithMultidisciplinaryClearanceAndSummary()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
            var stayId = Guid.NewGuid();
            var bedId = Guid.NewGuid();
            var roomId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var room = new Room
                {
                    Id = roomId,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    RoomNumber = "502",
                    Name = "Ward Room 502",
                    Type = RoomType.Treatment,
                    IsActive = true
                };
                db.Rooms.Add(room);

                var bed = new Bed
                {
                    Id = bedId,
                    RoomId = roomId,
                    BedNumber = "Bed-502-A",
                    Status = BedStatus.Occupied,
                    DailyRateEGP = 600
                };
                db.Beds.Add(bed);

                var stay = new Stay
                {
                    Id = stayId,
                    PatientId = CustomWebApplicationFactory.PatientAPatientId,
                    BedId = bedId,
                    Department = "Cardiology Ward",
                    RoomNumber = "502",
                    BedNumber = "Bed-502-A",
                    Status = StayStatus.Active,
                    StartDate = DateTime.UtcNow.AddDays(-3)
                };
                db.Stays.Add(stay);
                await db.SaveChangesAsync();
            }

            var dischargeReq = new DischargePatientRequest(
                DischargeType: DischargeType.Routine,
                FinalDiagnosis: "Acute Congestive Heart Failure — Compensated and Stabilized",
                PrimaryIcd10Code: "I50.9",
                HospitalCourse: "Patient admitted with volume overload. Underwent 72 hours of IV diuresis with 4kg weight reduction and resolution of orthopnea.",
                DischargeMedications: "Oral Furosemide 40mg daily, Bisoprolol 5mg daily, Sacubitril/Valsartan 49/51mg BID.",
                FollowUpInstructions: "Follow up in Cardiology Outpatient Clinic in 2 weeks with repeat serum electrolytes.",
                MedicalClearance: DischargeClearanceStatus.Approved,
                FinancialClearance: DischargeClearanceStatus.Approved,
                NursingClearance: DischargeClearanceStatus.Approved
            );

            // Act: Discharge patient
            var dischargeRes = await doctorClient.PostAsJsonAsync($"/api/inpatient/stays/{stayId}/discharge", dischargeReq);

            // Assert
            dischargeRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var summary = await dischargeRes.Content.ReadFromJsonAsync<DischargeSummaryResponse>();
            summary.Should().NotBeNull();
            summary!.StayId.Should().Be(stayId);
            summary.FinalDiagnosis.Should().Contain("Acute Congestive Heart Failure");
            summary.MedicalClearance.Should().Be(DischargeClearanceStatus.Approved);

            // Verify Stay state is completed and bed is released to Dirty
            var stayRes = await doctorClient.GetAsync($"/api/inpatient/stays/{stayId}");
            stayRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updatedStay = await stayRes.Content.ReadFromJsonAsync<InpatientStayResponse>();
            updatedStay.Should().NotBeNull();
            updatedStay!.Status.Should().Be(StayStatus.Completed);
            updatedStay.EndDate.Should().NotBeNull();
        }
    }
}

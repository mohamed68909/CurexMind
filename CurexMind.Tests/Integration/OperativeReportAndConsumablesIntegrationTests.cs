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
    public class OperativeReportAndConsumablesIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public OperativeReportAndConsumablesIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DoctorAndNurse_CanRecordOperativeReportAndTrackSurgicalImplants()
        {
            // Arrange
            var doctorClient = _factory.CreateDoctorClient();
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
                    ProcedureName = "Laparoscopic Inguinal Hernioplasty with Mesh",
                    Status = SurgeryStatus.InTheater
                };
                db.SurgeryBookings.Add(booking);
                await db.SaveChangesAsync();
            }

            // 1. Nurse adds surgical implant (Polypropylene Mesh) with lot/serial number
            var consumableReq = new AddSurgicalConsumableRequest(
                ItemName: "Bard 3DMax Polypropylene Mesh 10x15cm",
                Category: SurgicalConsumableCategory.Mesh,
                LotSerialNumber: "LOT-MESH-2026-99881",
                ExpiryDate: DateTime.UtcNow.AddYears(3),
                QuantityUsed: 1,
                UnitCostEGP: 1500,
                SterilityVerified: true,
                Notes: "Sterile packaging inspected prior to opening"
            );

            var consumableRes = await nurseClient.PostAsJsonAsync($"/api/surgeries/{surgeryId}/consumables", consumableReq);
            consumableRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var consumable = await consumableRes.Content.ReadFromJsonAsync<SurgicalConsumableResponse>();
            consumable.Should().NotBeNull();
            consumable!.LotSerialNumber.Should().Be("LOT-MESH-2026-99881");

            // 2. Doctor records comprehensive Operative Report & Post-Op Orders
            var opReportReq = new CreateOperativeReportRequest(
                PreOpDiagnosis: "Right indirect inguinal hernia, reducible",
                PostOpDiagnosis: "Right indirect inguinal hernia, repaired without complication",
                ProcedureDescription: "Under general anesthesia, 3 trocars placed. Preperitoneal space dissected. Hernia sac reduced from deep inguinal ring. Bard 3DMax mesh placed and secured with absorbable fixation tackers.",
                DvtProphylaxisOrders: "Enoxaparin 40mg SC daily starting 6h post-op + sequential compression devices.",
                PostOpAnalgesiaOrders: "Paracetamol 1g IV Q6H PRN pain, Tramadol 50mg IV for breakthrough pain.",
                WoundCareOrders: "Keep dressings clean and dry for 48 hours.",
                DietOrders: "Clear liquid diet progressing to regular as tolerated.",
                ActivityOrders: "Early ambulation encouraged. Avoid lifting > 5kg for 4 weeks."
            );

            var opReportRes = await doctorClient.PostAsJsonAsync($"/api/surgeries/{surgeryId}/operative-report", opReportReq);
            opReportRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var report = await opReportRes.Content.ReadFromJsonAsync<OperativeReportResponse>();
            report.Should().NotBeNull();
            report!.PostOpDiagnosis.Should().Contain("Right indirect inguinal hernia");
            report.DvtProphylaxisOrders.Should().Contain("Enoxaparin");

            // 3. Verify booking status updated to Completed
            var bookingRes = await doctorClient.GetAsync($"/api/surgeries/bookings/{surgeryId}");
            bookingRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updatedBooking = await bookingRes.Content.ReadFromJsonAsync<SurgeryBookingResponse>();
            updatedBooking.Should().NotBeNull();
            updatedBooking!.Status.Should().Be(SurgeryStatus.Completed);
        }
    }
}

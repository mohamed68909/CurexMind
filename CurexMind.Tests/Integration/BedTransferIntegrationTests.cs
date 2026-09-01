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
    public class BedTransferIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public BedTransferIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Staff_CanTransferPatientBed_AndCompleteHousekeepingLifecycle()
        {
            // Arrange
            var nurseClient = _factory.CreateNurseClient();
            var stayId = Guid.NewGuid();
            var bedAId = Guid.NewGuid();
            var bedBId = Guid.NewGuid();
            var roomId = Guid.NewGuid();

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var room = new Room
                {
                    Id = roomId,
                    ClinicId = CustomWebApplicationFactory.TestClinicId,
                    RoomNumber = "405",
                    Name = "Ward Room 405",
                    Type = RoomType.Treatment,
                    IsActive = true
                };
                db.Rooms.Add(room);

                var bedA = new Bed
                {
                    Id = bedAId,
                    RoomId = roomId,
                    BedNumber = "Bed-405-A",
                    Status = BedStatus.Occupied,
                    DailyRateEGP = 400
                };
                var bedB = new Bed
                {
                    Id = bedBId,
                    RoomId = roomId,
                    BedNumber = "Bed-405-B",
                    Status = BedStatus.Available,
                    DailyRateEGP = 400
                };
                db.Beds.AddRange(bedA, bedB);

                var stay = new Stay
                {
                    Id = stayId,
                    PatientId = CustomWebApplicationFactory.PatientBPatientId,
                    BedId = bedAId,
                    Department = "Inpatient Ward",
                    RoomNumber = "405",
                    BedNumber = "Bed-405-A",
                    Status = StayStatus.Active,
                    StartDate = DateTime.UtcNow
                };
                db.Stays.Add(stay);
                await db.SaveChangesAsync();
            }

            // Act 1: Transfer Bed from 405-A to 405-B
            var transferReq = new TransferBedRequest(
                TargetBedId: bedBId,
                TransferReason: "Patient requested window bed upon vacancy."
            );

            var transferRes = await nurseClient.PostAsJsonAsync($"/api/inpatient/stays/{stayId}/transfer-bed", transferReq);

            // Assert 1: Transfer Succeeded
            transferRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var transfer = await transferRes.Content.ReadFromJsonAsync<BedTransferResponse>();
            transfer.Should().NotBeNull();
            transfer!.ToBedId.Should().Be(bedBId);

            // Act 2: Housekeeping cleans old bed A (Dirty -> InCleaning -> Available)
            var cleanReq1 = new UpdateBedHousekeepingRequest(BedStatus.InCleaning, "Housekeeping staff sanitizing room");
            var cleanRes1 = await nurseClient.PutAsJsonAsync($"/api/inpatient/beds/{bedAId}/housekeeping", cleanReq1);
            cleanRes1.StatusCode.Should().Be(HttpStatusCode.OK);

            var cleanReq2 = new UpdateBedHousekeepingRequest(BedStatus.Available, "Bed inspected, freshly made and ready for admission");
            var cleanRes2 = await nurseClient.PutAsJsonAsync($"/api/inpatient/beds/{bedAId}/housekeeping", cleanReq2);
            cleanRes2.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}

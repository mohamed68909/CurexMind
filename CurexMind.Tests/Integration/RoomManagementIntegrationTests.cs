using CurexMind.API.Contracts.Rooms.Requests;
using CurexMind.API.Contracts.Rooms.Responses;
using CurexMind.API.Enums;
using CurexMind.Tests.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CurexMind.Tests.Integration
{
    public class RoomManagementIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public RoomManagementIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Admin_CanCreateRoom_Successfully()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();
            var roomNumber = $"R-{Guid.NewGuid():N}"[..8];
            var request = new CreateRoomRequest(
                ClinicId: CustomWebApplicationFactory.TestClinicId,
                RoomNumber: roomNumber,
                Name: "Examination Suite 1",
                Type: RoomType.Examination,
                IsActive: true,
                Notes: "Equipped with diagnostic ultrasound"
            );

            // Act
            var response = await adminClient.PostAsJsonAsync("/api/rooms", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var room = await response.Content.ReadFromJsonAsync<RoomResponse>();
            room.Should().NotBeNull();
            room!.RoomNumber.Should().Be(roomNumber);
            room.Type.Should().Be(RoomType.Examination);
            room.ClinicId.Should().Be(CustomWebApplicationFactory.TestClinicId);
            room.IsActive.Should().BeTrue();
        }

        [Fact]
        public async Task Admin_CreateDuplicateRoomNumber_InSameClinic_ReturnsBadRequest()
        {
            // Arrange
            var adminClient = _factory.CreateAdminClient();
            var roomNumber = $"R-DUP-{Guid.NewGuid():N}"[..10];
            var request1 = new CreateRoomRequest(
                ClinicId: CustomWebApplicationFactory.TestClinicId,
                RoomNumber: roomNumber,
                Name: "Room A",
                Type: RoomType.Consultation,
                IsActive: true
            );

            var res1 = await adminClient.PostAsJsonAsync("/api/rooms", request1);
            res1.StatusCode.Should().Be(HttpStatusCode.Created);

            // Act: Attempt creating same room number in same clinic
            var request2 = new CreateRoomRequest(
                ClinicId: CustomWebApplicationFactory.TestClinicId,
                RoomNumber: roomNumber,
                Name: "Room B",
                Type: RoomType.Operation,
                IsActive: true
            );

            var res2 = await adminClient.PostAsJsonAsync("/api/rooms", request2);

            // Assert
            res2.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetAll_WithClinicAndTypeFilter_ReturnsMatchingRooms()
        {
            // Arrange: Create an operation room
            var adminClient = _factory.CreateAdminClient();
            var opRoomNum = $"OP-{Guid.NewGuid():N}"[..8];
            var request = new CreateRoomRequest(
                ClinicId: CustomWebApplicationFactory.TestClinicId,
                RoomNumber: opRoomNum,
                Name: "Main Operation Theater",
                Type: RoomType.Operation,
                IsActive: true
            );

            var createRes = await adminClient.PostAsJsonAsync("/api/rooms", request);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);

            // Act: Query specifically for Operation rooms in TestClinicId
            var response = await adminClient.GetAsync($"/api/rooms?clinicId={CustomWebApplicationFactory.TestClinicId}&type={RoomType.Operation}&page=1&pageSize=10");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var paged = await response.Content.ReadFromJsonAsync<PagedRoomResponse>();
            paged.Should().NotBeNull();
            paged!.Items.Should().ContainSingle(r => r.RoomNumber == opRoomNum);
            paged.Items.All(r => r.Type == RoomType.Operation).Should().BeTrue();
        }

        [Fact]
        public async Task Admin_CanUpdateRoom_Successfully()
        {
            // Arrange: Create room first
            var adminClient = _factory.CreateAdminClient();
            var roomNum = $"R-UPD-{Guid.NewGuid():N}"[..8];
            var createReq = new CreateRoomRequest(
                ClinicId: CustomWebApplicationFactory.TestClinicId,
                RoomNumber: roomNum,
                Name: "Old Room Name",
                Type: RoomType.Lab,
                IsActive: true
            );

            var createRes = await adminClient.PostAsJsonAsync("/api/rooms", createReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await createRes.Content.ReadFromJsonAsync<RoomResponse>();

            var updateReq = new UpdateRoomRequest(
                ClinicId: CustomWebApplicationFactory.TestClinicId,
                RoomNumber: roomNum,
                Name: "Updated Modern Lab",
                Type: RoomType.Lab,
                IsActive: true,
                Notes: "Updated automated hematology analyzer"
            );

            // Act
            var updateRes = await adminClient.PutAsJsonAsync($"/api/rooms/{created!.Id}", updateReq);

            // Assert
            updateRes.StatusCode.Should().Be(HttpStatusCode.OK);
            var updated = await updateRes.Content.ReadFromJsonAsync<RoomResponse>();
            updated.Should().NotBeNull();
            updated!.Name.Should().Be("Updated Modern Lab");
            updated.Notes.Should().Be("Updated automated hematology analyzer");
        }

        [Fact]
        public async Task Admin_CanDeleteRoom_SoftDeletesSuccessfully()
        {
            // Arrange: Create a room
            var adminClient = _factory.CreateAdminClient();
            var roomNum = $"R-DEL-{Guid.NewGuid():N}"[..8];
            var createReq = new CreateRoomRequest(
                ClinicId: CustomWebApplicationFactory.TestClinicId,
                RoomNumber: roomNum,
                Name: "To be deleted",
                Type: RoomType.Emergency,
                IsActive: true
            );

            var createRes = await adminClient.PostAsJsonAsync("/api/rooms", createReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await createRes.Content.ReadFromJsonAsync<RoomResponse>();

            // Act: Delete room
            var deleteRes = await adminClient.DeleteAsync($"/api/rooms/{created!.Id}");

            // Assert
            deleteRes.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // Querying deleted room returns 404 (soft-deleted)
            var getRes = await adminClient.GetAsync($"/api/rooms/{created.Id}");
            getRes.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}

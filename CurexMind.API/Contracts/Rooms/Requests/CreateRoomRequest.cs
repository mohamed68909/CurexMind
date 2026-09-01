using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Rooms.Requests
{
    public record CreateRoomRequest(
        Guid ClinicId,
        string RoomNumber,
        string Name,
        RoomType Type,
        bool IsActive = true,
        string? Notes = null
    );
}

using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Rooms.Requests
{
    public record UpdateRoomRequest(
        Guid ClinicId,
        string RoomNumber,
        string Name,
        RoomType Type,
        bool IsActive,
        string? Notes = null
    );
}

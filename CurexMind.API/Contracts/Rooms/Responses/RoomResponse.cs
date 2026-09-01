using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Rooms.Responses
{
    public record RoomResponse(
        Guid Id,
        Guid ClinicId,
        string? ClinicName,
        string RoomNumber,
        string Name,
        RoomType Type,
        bool IsActive,
        string? Notes
    );
}

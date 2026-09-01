namespace CurexMind.API.Contracts.Rooms.Responses
{
    public record PagedRoomResponse(
        IReadOnlyList<RoomResponse> Items,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages
    );
}

namespace CurexMind.API.Contracts.Staff.Responses
{
    public record PagedStaffResponse(
        IReadOnlyList<StaffSummaryResponse> Items,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages
    );
}

namespace CurexMind.API.Contracts.Clinic.Respones
{
    public record PagedClinicResponse(
        IReadOnlyList<ClinicSummaryResponse> Items,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages
    );
}

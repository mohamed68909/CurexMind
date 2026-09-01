namespace CurexMind.API.Contracts.Clinic.Respones
{
    public record ClinicSummaryResponse(
        Guid Id,
        string Name,
        string Location,
        string? PhoneNumber,
        string? Email,
        bool IsActive,
        int DoctorsCount,
        int RoomsCount
    );
}

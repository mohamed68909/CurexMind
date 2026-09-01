namespace CurexMind.API.Contracts.Clinic.Requests
{
    public record CreateClinicRequest(
        string Name,
        string Location,
        string? Description,
        string? PhoneNumber,
        string? Email,
        TimeSpan? OpeningTime,
        TimeSpan? ClosingTime,
        string? WorkingDays,
        bool IsActive = true
    );
}

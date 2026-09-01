namespace CurexMind.API.Contracts.Clinic.Requests
{
    public record UpdateClinicRequest(
        string Name,
        string Location,
        string? Description,
        string? PhoneNumber,
        string? Email,
        TimeSpan? OpeningTime,
        TimeSpan? ClosingTime,
        string? WorkingDays,
        bool IsActive
    );
}

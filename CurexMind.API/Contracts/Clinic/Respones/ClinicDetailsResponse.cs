namespace CurexMind.API.Contracts.Clinic.Respones
{
    public record ClinicDetailsResponse(
        Guid Id,
        string Name,
        string Location,
        string? Description,
        string? PhoneNumber,
        string? Email,
        TimeSpan? OpeningTime,
        TimeSpan? ClosingTime,
        string? WorkingDays,
        bool IsActive,
        DateTime CreatedDate,
        int DoctorsCount,
        int RoomsCount,
        int StaffCount
    );
}

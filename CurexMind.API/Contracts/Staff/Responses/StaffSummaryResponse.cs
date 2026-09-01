namespace CurexMind.API.Contracts.Staff.Responses
{
    public record StaffSummaryResponse(
        string Id,
        string FullName,
        string Email,
        string PhoneNumber,
        string Role,
        Guid? ClinicId,
        string? ClinicName,
        bool IsDisabled
    );
}

namespace CurexMind.API.Contracts.Staff.Responses
{
    public record StaffDetailsResponse(
        string Id,
        string FullName,
        string Email,
        string UserName,
        string PhoneNumber,
        string Role,
        Guid? ClinicId,
        string? ClinicName,
        bool IsDisabled,
        IReadOnlyList<string> Permissions
    );
}

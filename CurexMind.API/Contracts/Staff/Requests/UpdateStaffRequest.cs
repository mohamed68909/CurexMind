namespace CurexMind.API.Contracts.Staff.Requests
{
    public record UpdateStaffRequest(
        string FullName,
        string PhoneNumber,
        string Role,
        Guid? ClinicId
    );
}

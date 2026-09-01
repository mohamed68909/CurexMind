namespace CurexMind.API.Contracts.Staff.Requests
{
    public record CreateStaffRequest(
        string FullName,
        string Email,
        string UserName,
        string PhoneNumber,
        string Password,
        string Role,
        Guid? ClinicId
    );
}

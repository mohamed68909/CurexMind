namespace CurexMind.API.Helpers
{
    public class UserHelpers : IUserHelpers
    {
        public string GetUserName(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return string.Empty;
            return email.Trim().ToLowerInvariant();
        }
    }
}

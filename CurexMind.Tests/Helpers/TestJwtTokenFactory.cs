using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CurexMind.Tests.Helpers
{
    public static class TestJwtTokenFactory
    {
        public const string TestJwtKey = "TEST_ONLY_SECURE_JWT_SECRET_KEY_MINIMUM_32_CHARACTERS_LONG_FOR_TESTS";
        public const string TestIssuer = "CurexMindTestIssuer";
        public const string TestAudience = "CurexMindTestAudience";

        public static string GenerateToken(
            string userId,
            string email,
            IEnumerable<string> roles,
            string? patientId = null,
            string? doctorId = null,
            IEnumerable<string>? permissions = null)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, userId),
                new(JwtRegisteredClaimNames.Email, email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.NameIdentifier, userId),
                new(ClaimTypes.Email, email),
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            if (permissions != null)
            {
                foreach (var perm in permissions)
                {
                    claims.Add(new Claim("permission", perm));
                }
            }

            if (!string.IsNullOrWhiteSpace(patientId))
            {
                claims.Add(new Claim("patientId", patientId));
            }

            if (!string.IsNullOrWhiteSpace(doctorId))
            {
                claims.Add(new Claim("doctorId", doctorId));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestJwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: TestIssuer,
                audience: TestAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

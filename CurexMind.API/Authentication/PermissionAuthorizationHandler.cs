using CurexMind.API.Abstractions.Consts;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Text.Json;

namespace CurexMind.API.Authentication
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            if (context.User?.Identity?.IsAuthenticated != true)
            {
                return Task.CompletedTask;
            }

            // 1. Check if user is Admin
            if (context.User.IsInRole(DefaultRoles.Admin.Name) ||
                context.User.FindAll("role").Any(c => string.Equals(c.Value, DefaultRoles.Admin.Name, StringComparison.OrdinalIgnoreCase)))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // 2. Check explicit permission claims
            var permissionClaims = context.User.FindAll("permission").Select(c => c.Value).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var permissionsJsonClaim = context.User.FindFirst("permissions")?.Value;
            if (!string.IsNullOrEmpty(permissionsJsonClaim))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<List<string>>(permissionsJsonClaim);
                    if (parsed != null)
                    {
                        foreach (var p in parsed)
                            permissionClaims.Add(p);
                    }
                }
                catch
                {
                    // If not JSON array, add direct string
                    permissionClaims.Add(permissionsJsonClaim);
                }
            }

            if (permissionClaims.Contains(requirement.Permission))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // 3. Check role-based derived permissions
            var roles = context.User.FindAll(ClaimTypes.Role)
                .Concat(context.User.FindAll("role"))
                .Select(c => c.Value)
                .Distinct()
                .ToList();
            var rolesJson = context.User.FindFirst("roles")?.Value;
            if (!string.IsNullOrEmpty(rolesJson))
            {
                try
                {
                    var parsedRoles = JsonSerializer.Deserialize<List<string>>(rolesJson);
                    if (parsedRoles != null)
                        roles.AddRange(parsedRoles);
                }
                catch
                {
                    roles.Add(rolesJson);
                }
            }

            var grantedPermissions = Permissions.GetPermissionsForRoles(roles);
            if (grantedPermissions.Contains(requirement.Permission, StringComparer.OrdinalIgnoreCase))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}

using CurexMind.API.Abstractions;
using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Staff.Requests;
using CurexMind.API.Contracts.Staff.Responses;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class StaffService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        ApplicationDbContext context,
        ILogger<StaffService> logger) : IStaffService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly ApplicationDbContext _context = context;
        private readonly ILogger<StaffService> _logger = logger;

        public async Task<Result<PagedStaffResponse>> GetAllAsync(
            Guid? clinicId = null,
            string? role = null,
            string? search = null,
            bool? isDisabled = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            // Single SQL query joining Users → UserRoles → Roles to avoid N+1
            var query = from u in _context.Users.AsNoTracking()
                        join ur in _context.UserRoles on u.Id equals ur.UserId
                        join r in _context.Roles on ur.RoleId equals r.Id
                        where r.Name != DefaultRoles.Patient.Name
                        select new { User = u, RoleName = r.Name };

            if (clinicId.HasValue)
            {
                query = query.Where(x => x.User.ClinicId == clinicId.Value);
            }

            if (isDisabled.HasValue)
            {
                query = query.Where(x => x.User.IsDisabled == isDisabled.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(x =>
                    x.User.FullName.ToLower().Contains(s) ||
                    (x.User.Email != null && x.User.Email.ToLower().Contains(s)) ||
                    (x.User.PhoneNumber != null && x.User.PhoneNumber.Contains(s)) ||
                    (x.User.UserName != null && x.User.UserName.ToLower().Contains(s)));
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(x => x.RoleName == role);
            }

            // Group by user to get primary role (first role alphabetically)
            var grouped = query
                .GroupBy(x => new
                {
                    x.User.Id,
                    x.User.FullName,
                    Email = x.User.Email ?? string.Empty,
                    Phone = x.User.PhoneNumber ?? string.Empty,
                    x.User.ClinicId,
                    x.User.IsDisabled
                })
                .Select(g => new
                {
                    g.Key.Id,
                    g.Key.FullName,
                    g.Key.Email,
                    g.Key.Phone,
                    g.Key.ClinicId,
                    g.Key.IsDisabled,
                    PrimaryRole = g.Min(x => x.RoleName) ?? "Staff"
                });

            var totalCount = await grouped.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var pagedUsers = await grouped
                .OrderBy(x => x.FullName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            // Fetch clinic names for the paged results only
            var clinicIds = pagedUsers.Where(u => u.ClinicId.HasValue).Select(u => u.ClinicId!.Value).Distinct().ToList();
            var clinicNames = clinicIds.Count > 0
                ? await _context.Set<Clinic>().AsNoTracking()
                    .Where(c => clinicIds.Contains(c.Id))
                    .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken)
                : new Dictionary<Guid, string>();

            var items = pagedUsers.Select(u => new StaffSummaryResponse(
                u.Id,
                u.FullName,
                u.Email,
                u.Phone,
                u.PrimaryRole,
                u.ClinicId,
                u.ClinicId.HasValue && clinicNames.TryGetValue(u.ClinicId.Value, out var cn) ? cn : null,
                u.IsDisabled
            )).ToList();

            return Result.Success(new PagedStaffResponse(
                items,
                page,
                pageSize,
                totalCount,
                totalPages
            ));
        }

        public async Task<Result<StaffDetailsResponse>> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.Users
                .Include(u => u.Clinic)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            if (user == null)
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.NotFound);
            }

            var roles = await _userManager.GetRolesAsync(user);
            var primaryRole = roles.FirstOrDefault() ?? "Staff";
            var permissions = Permissions.GetPermissionsForRoles(roles);

            return Result.Success(new StaffDetailsResponse(
                user.Id,
                user.FullName,
                user.Email ?? string.Empty,
                user.UserName ?? string.Empty,
                user.PhoneNumber ?? string.Empty,
                primaryRole,
                user.ClinicId,
                user.Clinic?.Name,
                user.IsDisabled,
                permissions
            ));
        }

        public async Task<Result<StaffDetailsResponse>> CreateAsync(CreateStaffRequest request, bool callerIsAdmin = false, CancellationToken cancellationToken = default)
        {
            if (!callerIsAdmin && string.Equals(request.Role, DefaultRoles.Admin.Name, StringComparison.OrdinalIgnoreCase))
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.AdminPrivilegeRequired);
            }

            if (!await _roleManager.RoleExistsAsync(request.Role))
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.InvalidRole);
            }

            if (await _userManager.FindByEmailAsync(request.Email) != null)
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.DuplicateEmail);
            }

            if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber, cancellationToken))
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.DuplicatePhoneNumber);
            }

            Clinic? clinic = null;
            if (request.ClinicId.HasValue)
            {
                clinic = await _context.Clinics.FindAsync([request.ClinicId.Value], cancellationToken);
                if (clinic == null)
                {
                    return Result.Failure<StaffDetailsResponse>(StaffErrors.ClinicNotFound);
                }
            }

            var user = new ApplicationUser
            {
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                UserName = request.UserName.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                ClinicId = request.ClinicId,
                EmailConfirmed = true,
                IsDisabled = false
            };

            var identityResult = await _userManager.CreateAsync(user, request.Password);
            if (!identityResult.Succeeded)
            {
                var msg = identityResult.Errors.FirstOrDefault()?.Description ?? "Failed to create staff user";
                return Result.Failure<StaffDetailsResponse>(new Error("Staff.CreateFailed", msg));
            }

            await _userManager.AddToRoleAsync(user, request.Role);

            _logger.LogInformation("Created staff user {Email} with role {Role} in clinic {ClinicId}", user.Email, request.Role, request.ClinicId);

            var permissions = Permissions.GetPermissionsForRole(request.Role);

            return Result.Success(new StaffDetailsResponse(
                user.Id,
                user.FullName,
                user.Email,
                user.UserName,
                user.PhoneNumber,
                request.Role,
                user.ClinicId,
                clinic?.Name,
                user.IsDisabled,
                permissions
            ));
        }

        public async Task<Result<StaffDetailsResponse>> UpdateAsync(string id, UpdateStaffRequest request, bool callerIsAdmin = false, CancellationToken cancellationToken = default)
        {
            if (!callerIsAdmin && string.Equals(request.Role, DefaultRoles.Admin.Name, StringComparison.OrdinalIgnoreCase))
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.AdminPrivilegeRequired);
            }

            var user = await _userManager.Users
                .Include(u => u.Clinic)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            if (user == null)
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.NotFound);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (!callerIsAdmin && currentRoles.Contains(DefaultRoles.Admin.Name, StringComparer.OrdinalIgnoreCase))
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.AdminPrivilegeRequired);
            }

            if (!await _roleManager.RoleExistsAsync(request.Role))
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.InvalidRole);
            }

            var duplicatePhone = await _userManager.Users
                .AnyAsync(u => u.Id != id && u.PhoneNumber == request.PhoneNumber, cancellationToken);

            if (duplicatePhone)
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.DuplicatePhoneNumber);
            }

            Clinic? clinic = null;
            if (request.ClinicId.HasValue)
            {
                clinic = await _context.Clinics.FindAsync([request.ClinicId.Value], cancellationToken);
                if (clinic == null)
                {
                    return Result.Failure<StaffDetailsResponse>(StaffErrors.ClinicNotFound);
                }
            }

            user.FullName = request.FullName.Trim();
            user.PhoneNumber = request.PhoneNumber.Trim();
            user.ClinicId = request.ClinicId;

            await _userManager.UpdateAsync(user);

            if (!currentRoles.Contains(request.Role, StringComparer.OrdinalIgnoreCase))
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, request.Role);
            }

            _logger.LogInformation("Updated staff user {StaffId}", user.Id);

            var permissions = Permissions.GetPermissionsForRole(request.Role);

            return Result.Success(new StaffDetailsResponse(
                user.Id,
                user.FullName,
                user.Email ?? string.Empty,
                user.UserName ?? string.Empty,
                user.PhoneNumber,
                request.Role,
                user.ClinicId,
                clinic?.Name ?? user.Clinic?.Name,
                user.IsDisabled,
                permissions
            ));
        }

        public async Task<Result<StaffDetailsResponse>> ToggleStatusAsync(string id, string currentUserId, bool callerIsAdmin = false, CancellationToken cancellationToken = default)
        {
            if (string.Equals(id, currentUserId, StringComparison.OrdinalIgnoreCase))
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.CannotDeactivateSelf);
            }

            var user = await _userManager.Users
                .Include(u => u.Clinic)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            if (user == null)
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.NotFound);
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (!callerIsAdmin && roles.Contains(DefaultRoles.Admin.Name, StringComparer.OrdinalIgnoreCase))
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.AdminPrivilegeRequired);
            }

            user.IsDisabled = !user.IsDisabled;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Toggled status for staff user {StaffId} to IsDisabled={IsDisabled}", user.Id, user.IsDisabled);

            var primaryRole = roles.FirstOrDefault() ?? "Staff";
            var permissions = Permissions.GetPermissionsForRoles(roles);

            return Result.Success(new StaffDetailsResponse(
                user.Id,
                user.FullName,
                user.Email ?? string.Empty,
                user.UserName ?? string.Empty,
                user.PhoneNumber ?? string.Empty,
                primaryRole,
                user.ClinicId,
                user.Clinic?.Name,
                user.IsDisabled,
                permissions
            ));
        }

        public async Task<Result> DeleteAsync(string id, string currentUserId, bool callerIsAdmin = false, CancellationToken cancellationToken = default)
        {
            if (string.Equals(id, currentUserId, StringComparison.OrdinalIgnoreCase))
            {
                return Result.Failure(StaffErrors.CannotDeactivateSelf);
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return Result.Failure(StaffErrors.NotFound);
            }

            var targetRoles = await _userManager.GetRolesAsync(user);
            if (!callerIsAdmin && targetRoles.Contains(DefaultRoles.Admin.Name, StringComparer.OrdinalIgnoreCase))
            {
                return Result.Failure(StaffErrors.AdminPrivilegeRequired);
            }

            // Soft-deactivate staff member
            user.IsDisabled = true;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Deactivated staff user {StaffId}", user.Id);

            return Result.Success();
        }
    }
}

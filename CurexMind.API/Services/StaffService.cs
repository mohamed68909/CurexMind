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
            var query = _userManager.Users
                .Include(u => u.Clinic)
                .AsQueryable();

            if (clinicId.HasValue)
            {
                query = query.Where(u => u.ClinicId == clinicId.Value);
            }

            if (isDisabled.HasValue)
            {
                query = query.Where(u => u.IsDisabled == isDisabled.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(u =>
                    u.FullName.ToLower().Contains(s) ||
                    (u.Email != null && u.Email.ToLower().Contains(s)) ||
                    (u.PhoneNumber != null && u.PhoneNumber.Contains(s)) ||
                    (u.UserName != null && u.UserName.ToLower().Contains(s)));
            }

            var users = await query
                .OrderBy(u => u.FullName)
                .ToListAsync(cancellationToken);

            var staffList = new List<StaffSummaryResponse>();

            foreach (var user in users)
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                // Exclude pure Patient accounts
                if (userRoles.Count == 1 && userRoles.Contains(DefaultRoles.Patient.Name))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(role) && !userRoles.Contains(role, StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                var primaryRole = userRoles.FirstOrDefault() ?? "Staff";
                staffList.Add(new StaffSummaryResponse(
                    user.Id,
                    user.FullName,
                    user.Email ?? string.Empty,
                    user.PhoneNumber ?? string.Empty,
                    primaryRole,
                    user.ClinicId,
                    user.Clinic?.Name,
                    user.IsDisabled
                ));
            }

            var totalCount = staffList.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var items = staffList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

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

        public async Task<Result<StaffDetailsResponse>> CreateAsync(CreateStaffRequest request, CancellationToken cancellationToken = default)
        {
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

        public async Task<Result<StaffDetailsResponse>> UpdateAsync(string id, UpdateStaffRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.Users
                .Include(u => u.Clinic)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            if (user == null)
            {
                return Result.Failure<StaffDetailsResponse>(StaffErrors.NotFound);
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

            var currentRoles = await _userManager.GetRolesAsync(user);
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

        public async Task<Result<StaffDetailsResponse>> ToggleStatusAsync(string id, string currentUserId, CancellationToken cancellationToken = default)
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

            user.IsDisabled = !user.IsDisabled;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Toggled status for staff user {StaffId} to IsDisabled={IsDisabled}", user.Id, user.IsDisabled);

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

        public async Task<Result> DeleteAsync(string id, string currentUserId, CancellationToken cancellationToken = default)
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

            // Soft-deactivate staff member
            user.IsDisabled = true;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Deactivated staff user {StaffId}", user.Id);

            return Result.Success();
        }
    }
}

using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Clinic.Requests;
using CurexMind.API.Contracts.Clinic.Respones;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class ClinicService(
        ApplicationDbContext context,
        ILogger<ClinicService> logger) : IClinicService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly ILogger<ClinicService> _logger = logger;

        public async Task<Result<PagedClinicResponse>> GetAllAsync(
            string? search = null,
            bool? isActive = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Clinics
                .AsNoTracking()
                .Include(c => c.Doctors)
                .Include(c => c.Rooms)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c => c.Name.ToLower().Contains(s) || c.Location.ToLower().Contains(s));
            }

            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var items = await query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new ClinicSummaryResponse(
                    c.Id,
                    c.Name,
                    c.Location,
                    c.PhoneNumber,
                    c.Email,
                    c.IsActive,
                    c.Doctors.Count(d => !d.IsDeleted),
                    c.Rooms.Count(r => !r.IsDeleted)
                ))
                .ToListAsync(cancellationToken);

            return Result.Success(new PagedClinicResponse(
                items,
                page,
                pageSize,
                totalCount,
                totalPages
            ));
        }

        public async Task<Result<ClinicDetailsResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var clinic = await _context.Clinics
                .AsNoTracking()
                .Include(c => c.Doctors)
                .Include(c => c.Rooms)
                .Include(c => c.StaffMembers)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (clinic == null)
            {
                return Result.Failure<ClinicDetailsResponse>(ClinicErrors.NotFound);
            }

            return Result.Success(new ClinicDetailsResponse(
                clinic.Id,
                clinic.Name,
                clinic.Location,
                clinic.Description,
                clinic.PhoneNumber,
                clinic.Email,
                clinic.OpeningTime,
                clinic.ClosingTime,
                clinic.WorkingDays,
                clinic.IsActive,
                clinic.CreatedDate,
                clinic.Doctors.Count(d => !d.IsDeleted),
                clinic.Rooms.Count(r => !r.IsDeleted),
                clinic.StaffMembers.Count(s => !s.IsDisabled)
            ));
        }

        public async Task<Result<ClinicDetailsResponse>> CreateAsync(CreateClinicRequest request, CancellationToken cancellationToken = default)
        {
            var nameExists = await _context.Clinics
                .AnyAsync(c => c.Name.ToLower() == request.Name.Trim().ToLower(), cancellationToken);

            if (nameExists)
            {
                return Result.Failure<ClinicDetailsResponse>(ClinicErrors.DuplicateName);
            }

            var clinic = new Clinic
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                Location = request.Location.Trim(),
                Description = request.Description?.Trim(),
                PhoneNumber = request.PhoneNumber?.Trim(),
                Email = request.Email?.Trim(),
                OpeningTime = request.OpeningTime,
                ClosingTime = request.ClosingTime,
                WorkingDays = request.WorkingDays?.Trim(),
                IsActive = request.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            await _context.Clinics.AddAsync(clinic, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created new clinic branch {ClinicName} ({ClinicId})", clinic.Name, clinic.Id);

            return Result.Success(new ClinicDetailsResponse(
                clinic.Id,
                clinic.Name,
                clinic.Location,
                clinic.Description,
                clinic.PhoneNumber,
                clinic.Email,
                clinic.OpeningTime,
                clinic.ClosingTime,
                clinic.WorkingDays,
                clinic.IsActive,
                clinic.CreatedDate,
                0,
                0,
                0
            ));
        }

        public async Task<Result<ClinicDetailsResponse>> UpdateAsync(Guid id, UpdateClinicRequest request, CancellationToken cancellationToken = default)
        {
            var clinic = await _context.Clinics
                .Include(c => c.Doctors)
                .Include(c => c.Rooms)
                .Include(c => c.StaffMembers)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (clinic == null)
            {
                return Result.Failure<ClinicDetailsResponse>(ClinicErrors.NotFound);
            }

            var duplicateName = await _context.Clinics
                .AnyAsync(c => c.Id != id && c.Name.ToLower() == request.Name.Trim().ToLower(), cancellationToken);

            if (duplicateName)
            {
                return Result.Failure<ClinicDetailsResponse>(ClinicErrors.DuplicateName);
            }

            clinic.Name = request.Name.Trim();
            clinic.Location = request.Location.Trim();
            clinic.Description = request.Description?.Trim();
            clinic.PhoneNumber = request.PhoneNumber?.Trim();
            clinic.Email = request.Email?.Trim();
            clinic.OpeningTime = request.OpeningTime;
            clinic.ClosingTime = request.ClosingTime;
            clinic.WorkingDays = request.WorkingDays?.Trim();
            clinic.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Updated clinic branch {ClinicId}", clinic.Id);

            return Result.Success(new ClinicDetailsResponse(
                clinic.Id,
                clinic.Name,
                clinic.Location,
                clinic.Description,
                clinic.PhoneNumber,
                clinic.Email,
                clinic.OpeningTime,
                clinic.ClosingTime,
                clinic.WorkingDays,
                clinic.IsActive,
                clinic.CreatedDate,
                clinic.Doctors.Count(d => !d.IsDeleted),
                clinic.Rooms.Count(r => !r.IsDeleted),
                clinic.StaffMembers.Count(s => !s.IsDisabled)
            ));
        }

        public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var clinic = await _context.Clinics
                .Include(c => c.Doctors)
                .Include(c => c.StaffMembers)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (clinic == null)
            {
                return Result.Failure(ClinicErrors.NotFound);
            }

            var hasActiveDoctors = clinic.Doctors.Any(d => !d.IsDeleted);
            var hasActiveStaff = clinic.StaffMembers.Any(s => !s.IsDisabled);

            if (hasActiveDoctors || hasActiveStaff)
            {
                return Result.Failure(ClinicErrors.CannotDeleteBranchWithActiveDoctors);
            }

            clinic.IsDeleted = true;
            clinic.IsActive = false;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Soft-deleted clinic branch {ClinicId}", clinic.Id);

            return Result.Success();
        }
    }
}

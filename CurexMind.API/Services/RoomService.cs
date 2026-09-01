using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Rooms.Requests;
using CurexMind.API.Contracts.Rooms.Responses;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class RoomService(
        ApplicationDbContext context,
        ILogger<RoomService> logger) : IRoomService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly ILogger<RoomService> _logger = logger;

        public async Task<Result<PagedRoomResponse>> GetAllAsync(
            Guid? clinicId = null,
            RoomType? type = null,
            bool? isActive = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Rooms
                .AsNoTracking()
                .Include(r => r.Clinic)
                .AsQueryable();

            if (clinicId.HasValue)
            {
                query = query.Where(r => r.ClinicId == clinicId.Value);
            }

            if (type.HasValue)
            {
                query = query.Where(r => r.Type == type.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(r => r.IsActive == isActive.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var items = await query
                .OrderBy(r => r.RoomNumber)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RoomResponse(
                    r.Id,
                    r.ClinicId,
                    r.Clinic.Name,
                    r.RoomNumber,
                    r.Name,
                    r.Type,
                    r.IsActive,
                    r.Notes
                ))
                .ToListAsync(cancellationToken);

            return Result.Success(new PagedRoomResponse(
                items,
                page,
                pageSize,
                totalCount,
                totalPages
            ));
        }

        public async Task<Result<RoomResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var room = await _context.Rooms
                .AsNoTracking()
                .Include(r => r.Clinic)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (room == null)
            {
                return Result.Failure<RoomResponse>(RoomErrors.NotFound);
            }

            return Result.Success(new RoomResponse(
                room.Id,
                room.ClinicId,
                room.Clinic.Name,
                room.RoomNumber,
                room.Name,
                room.Type,
                room.IsActive,
                room.Notes
            ));
        }

        public async Task<Result<RoomResponse>> CreateAsync(CreateRoomRequest request, CancellationToken cancellationToken = default)
        {
            var clinic = await _context.Clinics.FindAsync([request.ClinicId], cancellationToken);
            if (clinic == null)
            {
                return Result.Failure<RoomResponse>(RoomErrors.ClinicNotFound);
            }

            var duplicateNumber = await _context.Rooms
                .AnyAsync(r => r.ClinicId == request.ClinicId && r.RoomNumber.ToLower() == request.RoomNumber.Trim().ToLower(), cancellationToken);

            if (duplicateNumber)
            {
                return Result.Failure<RoomResponse>(RoomErrors.DuplicateNumberInClinic);
            }

            var room = new Room
            {
                Id = Guid.NewGuid(),
                ClinicId = request.ClinicId,
                RoomNumber = request.RoomNumber.Trim(),
                Name = request.Name.Trim(),
                Type = request.Type,
                IsActive = request.IsActive,
                Notes = request.Notes?.Trim()
            };

            await _context.Rooms.AddAsync(room, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created room {RoomNumber} in clinic {ClinicId}", room.RoomNumber, room.ClinicId);

            return Result.Success(new RoomResponse(
                room.Id,
                room.ClinicId,
                clinic.Name,
                room.RoomNumber,
                room.Name,
                room.Type,
                room.IsActive,
                room.Notes
            ));
        }

        public async Task<Result<RoomResponse>> UpdateAsync(Guid id, UpdateRoomRequest request, CancellationToken cancellationToken = default)
        {
            var room = await _context.Rooms
                .Include(r => r.Clinic)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (room == null)
            {
                return Result.Failure<RoomResponse>(RoomErrors.NotFound);
            }

            var clinic = await _context.Clinics.FindAsync([request.ClinicId], cancellationToken);
            if (clinic == null)
            {
                return Result.Failure<RoomResponse>(RoomErrors.ClinicNotFound);
            }

            var duplicateNumber = await _context.Rooms
                .AnyAsync(r => r.Id != id && r.ClinicId == request.ClinicId && r.RoomNumber.ToLower() == request.RoomNumber.Trim().ToLower(), cancellationToken);

            if (duplicateNumber)
            {
                return Result.Failure<RoomResponse>(RoomErrors.DuplicateNumberInClinic);
            }

            room.ClinicId = request.ClinicId;
            room.RoomNumber = request.RoomNumber.Trim();
            room.Name = request.Name.Trim();
            room.Type = request.Type;
            room.IsActive = request.IsActive;
            room.Notes = request.Notes?.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Updated room {RoomId}", room.Id);

            return Result.Success(new RoomResponse(
                room.Id,
                room.ClinicId,
                clinic.Name,
                room.RoomNumber,
                room.Name,
                room.Type,
                room.IsActive,
                room.Notes
            ));
        }

        public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var room = await _context.Rooms.FindAsync([id], cancellationToken);
            if (room == null)
            {
                return Result.Failure(RoomErrors.NotFound);
            }

            room.IsDeleted = true;
            room.IsActive = false;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Soft-deleted room {RoomId}", room.Id);

            return Result.Success();
        }
    }
}

using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Stay.Requests;
using CurexMind.API.Contracts.Stay.Responses;
using CurexMind.API.Entities;
using CurexMind.API.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CurexMind.API.Services
{
    public class StayService : IStayService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StayService> _logger;

        public StayService(ApplicationDbContext context, ILogger<StayService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Result<StayDetailsResponse>> CreateStayAsync(CreateStayRequest request, CancellationToken cancellationToken = default)
        {
            // 1. Validation Logic
            if (request.EndDate.HasValue && request.EndDate <= request.StartDate)
            {
                return Result.Failure<StayDetailsResponse>(new Error("Stay.InvalidDates", "End date must be after start date.", 400));
            }

            if (!Enum.IsDefined(typeof(StayType), request.StayType))
            {
                return Result.Failure<StayDetailsResponse>(new Error("Stay.InvalidType", "Invalid Stay Type value.", 400));
            }

            // 2. Use Execution Strategy to handle transactions safely with Retry Logic
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    // A. Check Patient
                    var patient = await _context.Patients
                        .Include(p => p.User)
                        .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancellationToken);

                    if (patient == null)
                        return Result.Failure<StayDetailsResponse>(StayErrors.InvalidPatient);

                    // B. Check Overlap
                    var overlappingStay = await _context.Stays
                        .AnyAsync(s => s.PatientId == request.PatientId &&
                                       s.Status == StayStatus.Active &&
                                       s.StartDate < (request.EndDate ?? DateTime.MaxValue) &&
                                       (s.EndDate ?? DateTime.MaxValue) > request.StartDate,
                                   cancellationToken);

                    if (overlappingStay)
                        return Result.Failure<StayDetailsResponse>(StayErrors.AlreadyExists);

                    // C. Create Stay
                    var stay = new Stay
                    {
                        Id = Guid.NewGuid(),
                        PatientId = request.PatientId,
                        Department = request.Department,
                        RoomNumber = request.RoomNumber,
                        BedNumber = request.BedNumber,
                        StayType = request.StayType,
                        Status = StayStatus.Active,
                        StartDate = request.StartDate,
                        EndDate = request.EndDate,
                        Notes = request.Notes
                    };

                    await _context.Stays.AddAsync(stay, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    // D. Build Response
                    var response = new StayDetailsResponse
                    {
                        StayId = stay.Id,
                        Patient = new PatientInfoDto
                        {
                            PatientId = patient.PatientId,
                            FullName = patient.User?.FullName ?? string.Empty,
                            Gender = patient.Gender.ToString(),
                            Age = (int)((DateTime.Today - patient.DateOfBirth).TotalDays / 365.25),
                            PhoneNumber = patient.User?.PhoneNumber ?? string.Empty
                        },
                        Stay = new StayInfoDto
                        {
                            Department = stay.Department,
                            RoomNumber = stay.RoomNumber,
                            BedNumber = stay.BedNumber,
                            RoomBed = $"{stay.RoomNumber}/{stay.BedNumber}",
                            StayType = stay.StayType.ToString(),
                            StartDate = stay.StartDate,
                            EndDate = stay.EndDate,
                            Status = stay.Status.ToString(),
                            Notes = stay.Notes
                        }
                    };

                    return Result.Success(response);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    _logger.LogError(ex, "Error creating stay");

                    var errorMessage = ex.InnerException?.Message ?? ex.Message;
                    return Result.Failure<StayDetailsResponse>(new Error("Stay.Exception", errorMessage, 500));
                }
            });
        }
        public async Task<Result> UpdateStayAsync(Guid stayId, UpdateStayRequest request, CancellationToken cancellationToken = default)
        {
            var stay = await _context.Stays.FindAsync(new object[] { stayId }, cancellationToken);
            if (stay == null) return Result.Failure(StayErrors.NotFound);

            stay.Department = request.Department;
            stay.RoomNumber = request.RoomNumber;
            stay.BedNumber = request.BedNumber;
            stay.StayType = request.StayType;
            stay.Status = request.Status;
            stay.StartDate = request.StartDate;
            stay.EndDate = request.EndDate;
            stay.Notes = request.Notes;

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stay");
                return Result.Failure(StayErrors.UpdateFailed);
            }
        }

        public async Task<Result> DeleteStayAsync(Guid stayId, CancellationToken cancellationToken = default)
        {
            var stay = await _context.Stays.FindAsync(new object[] { stayId }, cancellationToken);
            if (stay == null) return Result.Failure(StayErrors.NotFound);

            stay.IsDeleted = true;
            _context.Stays.Update(stay);

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stay");
                return Result.Failure(StayErrors.DeletionFailed);
            }
        }

        public async Task<Result> CheckoutStayAsync(Guid stayId, CancellationToken cancellationToken = default)
        {
            var stay = await _context.Stays
                .Include(s => s.Bed)
                .FirstOrDefaultAsync(s => s.Id == stayId, cancellationToken);

            if (stay == null)
                return Result.Failure(StayErrors.NotFound);

            if (stay.Status == StayStatus.Completed || stay.Status == StayStatus.Ended)
                return Result.Failure(StayErrors.AlreadyCheckedOut);

            stay.Status = StayStatus.Completed;
            stay.EndDate = DateTime.UtcNow;

            if (stay.Bed != null)
            {
                stay.Bed.Status = BedStatus.Dirty;
            }

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking out stay {StayId}", stayId);
                return Result.Failure(StayErrors.UpdateFailed);
            }
        }

        public async Task<Result<StayDetailsResponse>> GetStayByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var stay = await _context.Stays
                .AsNoTracking()
                .Include(s => s.Patient)
                .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

            if (stay == null) return Result.Failure<StayDetailsResponse>(StayErrors.NotFound);

            var response = new StayDetailsResponse
            {
                StayId = stay.Id,
                Patient = new PatientInfoDto
                {
                    PatientId = stay.Patient?.PatientId ?? Guid.Empty,
                    FullName = stay.Patient?.User?.FullName ?? string.Empty,
                    Gender = stay.Patient?.Gender.ToString() ?? "Unknown",
                    Age = stay.Patient != null ? CalculateAge(stay.Patient.DateOfBirth) : 0,
                    PhoneNumber = stay.Patient?.User?.PhoneNumber ?? string.Empty
                },
                Stay = new StayInfoDto
                {
                    Department = stay.Department,
                    RoomNumber = stay.RoomNumber,
                    BedNumber = stay.BedNumber,
                    RoomBed = $"{stay.RoomNumber}/{stay.BedNumber}",
                    StayType = stay.StayType.ToString(),
                    StartDate = stay.StartDate,
                    EndDate = stay.EndDate,
                    Status = stay.Status.ToString(),
                    Notes = stay.Notes
                }
            };

            return Result.Success(response);
        }

        public async Task<Result<PagedStayResponse>> GetAllStaysAsync(string? department, string? status, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            pageSize = Math.Min(pageSize, 100);

            IQueryable<Stay> query = _context.Stays.AsNoTracking().Include(s => s.Patient).ThenInclude(p => p!.User);

            if (!string.IsNullOrWhiteSpace(department))
                query = query.Where(s => s.Department.ToLower().Contains(department.ToLower()));

            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<StayStatus>(status, true, out var parsedStatus))
                query = query.Where(s => s.Status == parsedStatus);

            var total = await query.CountAsync(cancellationToken);

            var data = await query
                .OrderByDescending(s => s.StartDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var list = data.Select(s => new StayListResponse
            {
                StayId = s.Id,
                PatientName = s.Patient?.User?.FullName ?? string.Empty,
                Department = s.Department,
                RoomBed = $"{s.RoomNumber}/{s.BedNumber}",
                StayType = s.StayType.ToString(),
                Date = s.StartDate,
                Status = s.Status.ToString()
            }).ToList();

            return Result.Success(new PagedStayResponse
            {
                TotalCount = total,
                Stays = list
            });
        }

        private static int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}

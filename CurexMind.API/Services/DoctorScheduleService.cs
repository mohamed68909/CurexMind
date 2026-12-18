using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.DoctorWorkflow;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class DoctorScheduleService : IDoctorScheduleService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DoctorScheduleService> _logger;

        public DoctorScheduleService(
            ApplicationDbContext context,
            ILogger<DoctorScheduleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Result<IReadOnlyList<DoctorScheduleResponse>>> GetSchedulesByDoctorAsync(Guid doctorId, CancellationToken cancellationToken = default)
        {
            var schedules = await _context.DoctorSchedules
                .Where(s => s.DoctorId == doctorId)
                .Include(s => s.Doctor).ThenInclude(d => d!.User)
                .Include(s => s.Clinic)
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .Select(s => new DoctorScheduleResponse(
                    s.Id,
                    s.DoctorId,
                    s.Doctor != null ? (s.Doctor.FullName ?? s.Doctor.User!.FullName) : null,
                    s.ClinicId,
                    s.Clinic != null ? s.Clinic.Name : null,
                    s.DayOfWeek,
                    s.StartTime,
                    s.EndTime,
                    s.SlotDurationMinutes,
                    s.MaxPatientsPerDay,
                    s.IsActive,
                    s.Notes
                ))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<DoctorScheduleResponse>>(schedules);
        }

        public async Task<Result<IReadOnlyList<DoctorScheduleResponse>>> GetSchedulesByClinicAsync(Guid clinicId, CancellationToken cancellationToken = default)
        {
            var schedules = await _context.DoctorSchedules
                .Where(s => s.ClinicId == clinicId)
                .Include(s => s.Doctor).ThenInclude(d => d!.User)
                .Include(s => s.Clinic)
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .Select(s => new DoctorScheduleResponse(
                    s.Id,
                    s.DoctorId,
                    s.Doctor != null ? (s.Doctor.FullName ?? s.Doctor.User!.FullName) : null,
                    s.ClinicId,
                    s.Clinic != null ? s.Clinic.Name : null,
                    s.DayOfWeek,
                    s.StartTime,
                    s.EndTime,
                    s.SlotDurationMinutes,
                    s.MaxPatientsPerDay,
                    s.IsActive,
                    s.Notes
                ))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<DoctorScheduleResponse>>(schedules);
        }

        public async Task<Result<DoctorScheduleResponse>> CreateScheduleAsync(CreateDoctorScheduleRequest request, CancellationToken cancellationToken = default)
        {
            var doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);
            if (doctor == null)
            {
                return Result.Failure<DoctorScheduleResponse>(DoctorWorkflowErrors.DoctorNotFound);
            }

            var clinic = await _context.Clinics.FirstOrDefaultAsync(c => c.Id == request.ClinicId, cancellationToken);
            if (clinic == null)
            {
                return Result.Failure<DoctorScheduleResponse>(DoctorWorkflowErrors.ClinicNotFound);
            }

            // Check overlapping schedule for same doctor and day
            var hasOverlap = await _context.DoctorSchedules
                .AnyAsync(s => s.DoctorId == request.DoctorId &&
                               s.DayOfWeek == request.DayOfWeek &&
                               s.IsActive &&
                               s.StartTime < request.EndTime &&
                               s.EndTime > request.StartTime,
                          cancellationToken);

            if (hasOverlap)
            {
                return Result.Failure<DoctorScheduleResponse>(DoctorWorkflowErrors.ScheduleConflict);
            }

            var schedule = new DoctorSchedule
            {
                Id = Guid.NewGuid(),
                DoctorId = request.DoctorId,
                ClinicId = request.ClinicId,
                DayOfWeek = request.DayOfWeek,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                SlotDurationMinutes = request.SlotDurationMinutes,
                MaxPatientsPerDay = request.MaxPatientsPerDay,
                IsActive = true,
                Notes = request.Notes?.Trim()
            };

            await _context.DoctorSchedules.AddAsync(schedule, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new DoctorScheduleResponse(
                schedule.Id,
                schedule.DoctorId,
                doctor.FullName ?? doctor.User?.FullName,
                schedule.ClinicId,
                clinic.Name,
                schedule.DayOfWeek,
                schedule.StartTime,
                schedule.EndTime,
                schedule.SlotDurationMinutes,
                schedule.MaxPatientsPerDay,
                schedule.IsActive,
                schedule.Notes
            ));
        }

        public async Task<Result<DoctorScheduleResponse>> UpdateScheduleAsync(Guid scheduleId, UpdateDoctorScheduleRequest request, CancellationToken cancellationToken = default)
        {
            var schedule = await _context.DoctorSchedules
                .Include(s => s.Doctor).ThenInclude(d => d!.User)
                .Include(s => s.Clinic)
                .FirstOrDefaultAsync(s => s.Id == scheduleId, cancellationToken);

            if (schedule == null)
            {
                return Result.Failure<DoctorScheduleResponse>(DoctorWorkflowErrors.ScheduleNotFound);
            }

            if (request.IsActive)
            {
                var hasOverlap = await _context.DoctorSchedules
                    .AnyAsync(s => s.Id != scheduleId &&
                                   s.DoctorId == schedule.DoctorId &&
                                   s.DayOfWeek == request.DayOfWeek &&
                                   s.IsActive &&
                                   s.StartTime < request.EndTime &&
                                   s.EndTime > request.StartTime,
                              cancellationToken);

                if (hasOverlap)
                {
                    return Result.Failure<DoctorScheduleResponse>(DoctorWorkflowErrors.ScheduleConflict);
                }
            }

            schedule.DayOfWeek = request.DayOfWeek;
            schedule.StartTime = request.StartTime;
            schedule.EndTime = request.EndTime;
            schedule.SlotDurationMinutes = request.SlotDurationMinutes;
            schedule.MaxPatientsPerDay = request.MaxPatientsPerDay;
            schedule.IsActive = request.IsActive;
            schedule.Notes = request.Notes?.Trim();

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new DoctorScheduleResponse(
                schedule.Id,
                schedule.DoctorId,
                schedule.Doctor != null ? (schedule.Doctor.FullName ?? schedule.Doctor.User?.FullName) : null,
                schedule.ClinicId,
                schedule.Clinic != null ? schedule.Clinic.Name : null,
                schedule.DayOfWeek,
                schedule.StartTime,
                schedule.EndTime,
                schedule.SlotDurationMinutes,
                schedule.MaxPatientsPerDay,
                schedule.IsActive,
                schedule.Notes
            ));
        }

        public async Task<Result> DeleteScheduleAsync(Guid scheduleId, CancellationToken cancellationToken = default)
        {
            var schedule = await _context.DoctorSchedules.FindAsync([scheduleId], cancellationToken);
            if (schedule == null)
            {
                return Result.Failure(DoctorWorkflowErrors.ScheduleNotFound);
            }

            schedule.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        public async Task<Result<IReadOnlyList<DoctorLeaveResponse>>> GetLeavesByDoctorAsync(Guid doctorId, CancellationToken cancellationToken = default)
        {
            var leaves = await _context.DoctorLeaves
                .Where(l => l.DoctorId == doctorId)
                .OrderByDescending(l => l.StartDate)
                .Select(l => new DoctorLeaveResponse(
                    l.Id,
                    l.DoctorId,
                    l.StartDate,
                    l.EndDate,
                    l.Reason,
                    l.IsApproved
                ))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<DoctorLeaveResponse>>(leaves);
        }

        public async Task<Result<DoctorLeaveResponse>> CreateLeaveAsync(Guid doctorId, CreateDoctorLeaveRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Doctors.AnyAsync(d => d.Id == doctorId, cancellationToken))
            {
                return Result.Failure<DoctorLeaveResponse>(DoctorWorkflowErrors.DoctorNotFound);
            }

            var overlap = await _context.DoctorLeaves
                .AnyAsync(l => l.DoctorId == doctorId &&
                               l.IsApproved &&
                               l.StartDate <= request.EndDate &&
                               l.EndDate >= request.StartDate,
                          cancellationToken);

            if (overlap)
            {
                return Result.Failure<DoctorLeaveResponse>(DoctorWorkflowErrors.LeaveConflict);
            }

            var leave = new DoctorLeave
            {
                Id = Guid.NewGuid(),
                DoctorId = doctorId,
                StartDate = request.StartDate.Date,
                EndDate = request.EndDate.Date.AddDays(1).AddTicks(-1),
                Reason = request.Reason.Trim(),
                IsApproved = true
            };

            await _context.DoctorLeaves.AddAsync(leave, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new DoctorLeaveResponse(
                leave.Id,
                leave.DoctorId,
                leave.StartDate,
                leave.EndDate,
                leave.Reason,
                leave.IsApproved
            ));
        }

        public async Task<Result> DeleteLeaveAsync(Guid leaveId, CancellationToken cancellationToken = default)
        {
            var leave = await _context.DoctorLeaves.FindAsync([leaveId], cancellationToken);
            if (leave == null)
            {
                return Result.Failure(DoctorWorkflowErrors.LeaveNotFound);
            }

            leave.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        public async Task<Result<IReadOnlyList<AvailableSlotResponse>>> GetAvailableSlotsAsync(Guid doctorId, Guid clinicId, DateOnly date, CancellationToken cancellationToken = default)
        {
            var targetDate = date.ToDateTime(TimeOnly.MinValue);

            // 1. Check if doctor is on approved leave on target date
            var onLeave = await _context.DoctorLeaves
                .AnyAsync(l => l.DoctorId == doctorId &&
                               l.IsApproved &&
                               l.StartDate <= targetDate &&
                               l.EndDate >= targetDate,
                          cancellationToken);

            if (onLeave)
            {
                return Result.Success<IReadOnlyList<AvailableSlotResponse>>(Array.Empty<AvailableSlotResponse>());
            }

            // 2. Get active schedule for day of week
            var dayOfWeek = date.DayOfWeek;
            var schedule = await _context.DoctorSchedules
                .FirstOrDefaultAsync(s => s.DoctorId == doctorId &&
                                          s.ClinicId == clinicId &&
                                          s.DayOfWeek == dayOfWeek &&
                                          s.IsActive,
                                     cancellationToken);

            if (schedule == null)
            {
                return Result.Success<IReadOnlyList<AvailableSlotResponse>>(Array.Empty<AvailableSlotResponse>());
            }

            // 3. Generate slots
            var bookedAppointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId &&
                            a.ClinicId == clinicId &&
                            a.AppointmentDate.Date == targetDate.Date)
                .Select(a => a.AppointmentDate)
                .ToListAsync(cancellationToken);

            var slots = new List<AvailableSlotResponse>();
            var current = schedule.StartTime;
            var duration = TimeSpan.FromMinutes(schedule.SlotDurationMinutes);

            // Guard against infinite loop if SlotDurationMinutes is zero or negative
            if (schedule.SlotDurationMinutes <= 0)
            {
                return Result.Success<IReadOnlyList<AvailableSlotResponse>>(Array.Empty<AvailableSlotResponse>());
            }

            while (current.Add(duration) <= schedule.EndTime)
            {
                var slotDateTime = date.ToDateTime(current);
                var isBooked = bookedAppointments.Any(b => Math.Abs((b - slotDateTime).TotalMinutes) < schedule.SlotDurationMinutes);

                slots.Add(new AvailableSlotResponse(slotDateTime, schedule.SlotDurationMinutes, isBooked));
                current = current.Add(duration);
            }

            return Result.Success<IReadOnlyList<AvailableSlotResponse>>(slots);
        }
    }
}

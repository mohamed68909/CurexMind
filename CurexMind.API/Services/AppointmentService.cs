using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Appinments.Requests;
using CurexMind.API.Contracts.Appinments.Respones;

using CurexMind.API.Contracts.Appointments.Responses;
using CurexMind.API.Contracts.Doctors.Respones;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace CurexMind.API.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<AppointmentDto>> CreateAppointmentAsync(CreateAppointmentDto request, CancellationToken cancel)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PatientId == request.PatientId, cancel);

            var doctor = await _context.Doctors
                .Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancel);

            if (patient == null) return Result.Failure<AppointmentDto>(AppointmentErrors.InvalidPatient);
            if (doctor == null) return Result.Failure<AppointmentDto>(AppointmentErrors.InvalidDoctor);
            if (request.Date.Date < DateTime.UtcNow.Date) return Result.Failure<AppointmentDto>(AppointmentErrors.InvalidDate);

            var duration = request.DurationMinutes > 0 ? request.DurationMinutes : 30;

            // Use execution strategy to support SQL Server retry logic with explicit transactions
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction = null;
                if (_context.Database.IsRelational())
                {
                    transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancel);
                }

                try
                {
                    var conflict = await HasConflictAsync(request.DoctorId, request.Date, request.Time, duration, null, cancel);

                    if (conflict)
                    {
                        if (transaction != null) await transaction.RollbackAsync(cancel);
                        return Result.Failure<AppointmentDto>(AppointmentErrors.AlreadyExists);
                    }

                    var appointment = new Appointment
                    {
                        Id = Guid.NewGuid(),
                        PatientId = patient.PatientId,
                        DoctorId = doctor.Id,
                        ClinicId = doctor.ClinicId,
                        AppointmentDate = request.Date.Date,
                        AppointmentTime = request.Time,
                        Duration = duration,
                        Type = request.AppointmentType,
                        Status = request.Status ?? AppointmentStatus.Waiting,
                        Notes = request.Notes,
                        IsDeleted = false,
                        UpdatedOn = DateTime.UtcNow
                    };

                    _context.Appointments.Add(appointment);
                    await _context.SaveChangesAsync(cancel);

                    if (transaction != null)
                    {
                        await transaction.CommitAsync(cancel);
                    }

                    var dto = new AppointmentDto
                    {
                        AppointmentId = appointment.Id,
                        PatientName = patient.User?.FullName ?? "No Patient",
                        DoctorName = doctor.FullName ?? "No Doctor",
                        ClinicName = doctor.Clinic?.Name ?? "No Clinic",
                        AppointmentType = appointment.Type.ToString(),
                        Status = appointment.Status.ToString(),
                        Date = appointment.AppointmentDate,
                        Time = appointment.AppointmentTime.ToString(@"hh\:mm"),
                        DurationMinutes = appointment.Duration,
                        Notes = appointment.Notes,
                    };

                    return Result.Success(dto);
                }
                catch (DbUpdateException)
                {
                    if (transaction != null) await transaction.RollbackAsync(cancel);
                    return Result.Failure<AppointmentDto>(AppointmentErrors.AlreadyExists);
                }
                finally
                {
                    if (transaction != null) await transaction.DisposeAsync();
                }
            });
        }

        public async Task<Result> UpdateAppointmentAsync(UpdateAppointmentDto request, CancellationToken cancel)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == request.AppointmentId && !a.IsDeleted, cancel);

            if (appointment == null) return Result.Failure(AppointmentErrors.NotFound);

            var duration = request.DurationMinutes > 0 ? request.DurationMinutes : 30;

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction = null;
                if (_context.Database.IsRelational())
                {
                    transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancel);
                }

                try
                {
                    var conflict = await HasConflictAsync(request.DoctorId, request.Date, request.Time, duration, request.AppointmentId, cancel);
                    if (conflict)
                    {
                        if (transaction != null) await transaction.RollbackAsync(cancel);
                        return Result.Failure(AppointmentErrors.AlreadyExists);
                    }

                    appointment.PatientId = request.PatientId;
                    appointment.DoctorId = request.DoctorId;
                    appointment.ClinicId = request.ClinicId;
                    appointment.AppointmentDate = request.Date.Date;
                    appointment.AppointmentTime = request.Time;
                    appointment.Duration = duration;
                    appointment.Type = request.AppointmentType;
                    appointment.Status = request.Status ?? AppointmentStatus.Waiting;
                    appointment.Notes = request.Notes;
                    appointment.UpdatedOn = DateTime.UtcNow;

                    _context.Appointments.Update(appointment);
                    await _context.SaveChangesAsync(cancel);

                    if (transaction != null)
                    {
                        await transaction.CommitAsync(cancel);
                    }

                    return Result.Success();
                }
                catch (DbUpdateException)
                {
                    if (transaction != null) await transaction.RollbackAsync(cancel);
                    return Result.Failure(AppointmentErrors.AlreadyExists);
                }
                finally
                {
                    if (transaction != null) await transaction.DisposeAsync();
                }
            });
        }

        public async Task<Result> DeleteAppointmentAsync(Guid appointmentId, CancellationToken cancel)
        {
            var appointment = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == appointmentId, cancel);
            if (appointment == null) return Result.Failure(AppointmentErrors.NotFound);

            appointment.IsDeleted = true;
            appointment.Status = AppointmentStatus.Cancel;

            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync(cancel);

            return Result.Success();
        }

        public async Task<Result<PagedAppointmentResponse>> GetAllAppointmentsAsync(int page, int pageSize, CancellationToken cancel)
        {
            var query = _context.Appointments
                .Where(a => !a.IsDeleted)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Clinic);

            var totalCount = await query.CountAsync(cancel);
            if (totalCount == 0)
            {
                return Result.Success(new PagedAppointmentResponse(
                    Data: Enumerable.Empty<ResponseDetailsAllAppointment>(),
                    TotalCount: 0,
                    Page: page,
                    PageSize: pageSize,
                    TotalPages: 0
                ));
            }

            var appointments = await query
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancel);

            var data = appointments.Select(a => new ResponseDetailsAllAppointment(
                AppointmentId: a.Id,
                PatientName: a.Patient?.User?.FullName ?? "No Patient",
                DoctorName: a.Doctor?.FullName ?? "No Doctor",
                Clinic: a.Doctor?.Clinic?.Name ?? "No Clinic",
                AppointmentDate: a.AppointmentDate,
                AppointmentTime: a.AppointmentTime.ToString(@"hh\:mm"),
                AppointmentType: a.Type,
                Status: a.Status
            )).ToList();

            var response = new PagedAppointmentResponse(
                Data: data,
                TotalCount: totalCount,
                Page: page,
                PageSize: pageSize,
                TotalPages: (int)Math.Ceiling(totalCount / (double)pageSize)
            );

            return Result.Success(response);
        }

        public async Task<Result<AppointmentDetailsResponse>> GetAppointmentsByIdAsync(
            Guid appointmentId,
            CancellationToken cancel)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Clinic)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
               
                .FirstOrDefaultAsync(a => a.Id == appointmentId && !a.IsDeleted, cancel);

            if (appointment == null)
                return Result.Failure<AppointmentDetailsResponse>(AppointmentErrors.NotFound);

            var createdByName = "System";
            if (!string.IsNullOrEmpty(appointment.CreatedById) && appointment.CreatedById != "System")
            {
                var createdByUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == appointment.CreatedById, cancel);
                if (createdByUser != null)
                {
                    createdByName = createdByUser.FullName;
                }
            }

            var updatedByName = "System";
            if (!string.IsNullOrEmpty(appointment.UpdatedById) && appointment.UpdatedById != "System")
            {
                var updatedByUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == appointment.UpdatedById, cancel);
                if (updatedByUser != null)
                {
                    updatedByName = updatedByUser.FullName;
                }
            }

            var activityLog = new List<ActivityLogItem>
            {
                new ActivityLogItem
                {
                    Action = "Created",
                    By = createdByName,
                    Date = appointment.CreatedOn.ToString("yyyy-MM-dd")
                }
            };

            if (appointment.UpdatedOn != null)
            {
                activityLog.Add(new ActivityLogItem
                {
                    Action = "Last Modified",
                    By = updatedByName,
                    Date = appointment.UpdatedOn.Value.ToString("yyyy-MM-dd")
                });
            }

            var response = new AppointmentDetailsResponse
            {
                AppointmentId = appointment.Id.ToString(),
                Status = appointment.Status.ToString(),
                DoctorId = appointment.DoctorId,
                ClinicId = appointment.ClinicId,
                AppointmentType = appointment.Type.ToString(),
                Price = appointment.Doctor?.Price ?? 0m,
                ReferenceCode = $"APT-{appointment.Id.ToString("N")[..8].ToUpperInvariant()}",
                PaymentStatus = appointment.PaymentStatus.ToString(),

                DoctorDetails = new DoctorDetails
                {
                    Name = appointment.Doctor?.FullName ?? "No Doctor",
                    ClinicName = appointment.Doctor?.Clinic?.Name ?? "No Clinic"
                },

                PatientSummary = appointment.Patient == null
                    ? new PatientSummary()
                    : new PatientSummary
                    {
                        PatientId = appointment.Patient.PatientId.ToString(),
                        Name = appointment.Patient.User?.FullName ?? string.Empty,
                        Gender = appointment.Patient.Gender.ToString(),

                        Age = CalculateAge(appointment.Patient.DateOfBirth),

                        Phone = appointment.Patient.User?.PhoneNumber ?? string.Empty,
                        NationalId = appointment.Patient.NationalId ?? string.Empty,
                        ProfileImageUrl = appointment.Patient.User?.ProfileImage
                    },

                BookingTime = new BookingTime
                {
                    Date = appointment.AppointmentDate.ToString("yyyy-MM-dd"),
                    Time = appointment.AppointmentTime.ToString(@"hh\:mm"),
                    DurationMinutes = appointment.Duration
                },

                Notes = appointment.Notes ?? string.Empty,

                ActivityLog = activityLog
            };

            return Result.Success(response);
        }


        public async Task<Result<List<MyAppointmentResponse>>>
GetMyAppointmentsAsync(
    Guid patientId,
    AppointmentFilter filter,
    CancellationToken cancel)
        {
            var query = _context.Appointments
      .AsNoTracking()
      .Where(a => a.PatientId == patientId && !a.IsDeleted)
      .Include(a => a.Doctor)
          .ThenInclude(d => d.Clinic)
      .AsQueryable();


            var today = DateTime.UtcNow.Date;

            query = filter switch
            {
                AppointmentFilter.Upcoming =>
                    query.Where(a => a.AppointmentDate >= today),

                AppointmentFilter.Past =>
                    query.Where(a => a.AppointmentDate < today),

                _ => query
            };

            var appointments = await query
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.AppointmentTime)
                .ToListAsync(cancel);

            if (!appointments.Any())
                return Result.Success(new List<MyAppointmentResponse>());

            var response = appointments.Select(a => new MyAppointmentResponse(
    AppointmentId: a.Id,
    DoctorName: a.Doctor?.FullName ?? "No Doctor",
    Specialty: a.Doctor?.Specialization ?? "General",
    ClinicName: a.Doctor?.Clinic?.Name ?? "No Clinic",
    Date: a.AppointmentDate,
    Time: a.AppointmentTime.ToString(@"hh\:mm"),
    Type: a.Type,
    Status: a.Status,
    IsPaid: a.PaymentStatus == PaymentStatus.Success,
    IsConfirmed: a.Status == AppointmentStatus.Confirmed,
    DoctorId: a.DoctorId
)).ToList();


            return Result.Success(response);
        }


        public async Task<Result<ResponserAppointmentDto>> CreateAppointmentPatientAsync(BookAppointmentRequest request, Guid User, CancellationToken cancel)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.Id == Guid.Parse(request.DoctorId), cancel);

            if (doctor == null) return Result.Failure<ResponserAppointmentDto>(AppointmentErrors.InvalidDoctor);
            if (request.Date.Date < DateTime.UtcNow.Date) return Result.Failure<ResponserAppointmentDto>(AppointmentErrors.InvalidDate);

            var duration = 30;

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction = null;
                if (_context.Database.IsRelational())
                {
                    transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancel);
                }

                try
                {
                    var conflict = await HasConflictAsync(doctor.Id, request.Date, request.Time, duration, null, cancel);

                    if (conflict)
                    {
                        if (transaction != null) await transaction.RollbackAsync(cancel);
                        return Result.Failure<ResponserAppointmentDto>(AppointmentErrors.AlreadyExists);
                    }

                    var appointment = new Appointment
                    {
                        Id = Guid.NewGuid(),
                        PatientId = User,
                        DoctorId = doctor.Id,
                        ClinicId = doctor.ClinicId,
                        AppointmentDate = request.Date.Date,
                        AppointmentTime = request.Time,
                        Duration = duration,
                        Type = request.ConsultationType == "Video_Consultation" ? AppointmentType.First_Visit : AppointmentType.Initial_Exam,
                        Status = AppointmentStatus.Waiting,
                        Notes = request.ReasonForVisit,
                        IsDeleted = false,
                        UpdatedOn = DateTime.UtcNow
                    };

                    _context.Appointments.Add(appointment);
                    await _context.SaveChangesAsync(cancel);

                    if (transaction != null)
                    {
                        await transaction.CommitAsync(cancel);
                    }

                    return Result.Success(new ResponserAppointmentDto
                    {
                        AppointmentId = appointment.Id,
                    });
                }
                catch (DbUpdateException)
                {
                    if (transaction != null) await transaction.RollbackAsync(cancel);
                    return Result.Failure<ResponserAppointmentDto>(AppointmentErrors.AlreadyExists);
                }
                finally
                {
                    if (transaction != null) await transaction.DisposeAsync();
                }
            });
        }

        private async Task<bool> HasConflictAsync(
            Guid doctorId,
            DateTime date,
            TimeSpan startTime,
            int durationMinutes,
            Guid? excludeAppointmentId = null,
            CancellationToken cancel = default)
        {
            var requestedDuration = durationMinutes > 0 ? durationMinutes : 30;
            var requestedEnd = startTime.Add(TimeSpan.FromMinutes(requestedDuration));

            var existingAppointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId &&
                            a.AppointmentDate == date.Date &&
                            a.Status != AppointmentStatus.Cancel &&
                            (excludeAppointmentId == null || a.Id != excludeAppointmentId))
                .Select(a => new { a.Id, a.AppointmentTime, a.Duration })
                .ToListAsync(cancel);

            return existingAppointments.Any(a =>
            {
                var existingStart = a.AppointmentTime;
                var existingDuration = a.Duration > 0 ? a.Duration : 30;
                var existingEnd = existingStart.Add(TimeSpan.FromMinutes(existingDuration));

                return existingStart < requestedEnd && existingEnd > startTime;
            });
        }

        private static int CalculateAge(DateTime dob)
        {
            var today = DateTime.Today;
            int age = today.Year - dob.Year;
            if (dob > today.AddYears(-age)) age--;
            return age;
        }
    }
}

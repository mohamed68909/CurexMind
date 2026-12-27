using CurexMind.API.Abstractions;
using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Operation.Response;
using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Contracts.Patient.Respones;
using CurexMind.API.Contracts.Patient.Responses;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<PatientService> _logger;
        private readonly IImageFileService _imageFileService;

        public PatientService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<PatientService> logger,
            IImageFileService imageFileService)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
            _imageFileService = imageFileService;
        }

        public async Task<Result<PatientCreateResponseDto>> CreateAsync(
            string UserId,
            IFormFile? profileImage,
            PatientRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var isInMemory = _context.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = isInMemory ? null : await _context.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber, cancellationToken))
                        return Result.Failure<PatientCreateResponseDto>(UserErrors.DuplicatePhoneNumber);

                    if (!string.IsNullOrEmpty(request.Email)
                        && await _userManager.FindByEmailAsync(request.Email) != null)
                        return Result.Failure<PatientCreateResponseDto>(UserErrors.DuplicatedEmail);

                    if (!string.IsNullOrEmpty(request.NationalId)
                        && await _context.Patients.AnyAsync(p => p.NationalId == request.NationalId, cancellationToken))
                        return Result.Failure<PatientCreateResponseDto>(PatientErrors.DuplicateNationalId);

                    if (!string.IsNullOrEmpty(request.PassportNumber)
                        && await _context.Patients.AnyAsync(p => p.PassportNumber == request.PassportNumber, cancellationToken))
                        return Result.Failure<PatientCreateResponseDto>(PatientMedicalErrors.DuplicatePassportNumber);

                    var user = new ApplicationUser
                    {
                        FullName = request.FullName.Trim(),
                        Email = request.Email.Trim(),
                        UserName = request.UserName.Trim(),
                        PhoneNumber = request.PhoneNumber.Trim(),
                        EmailConfirmed = true
                    };

                    var identityResult = await _userManager.CreateAsync(user);
                    if (!identityResult.Succeeded)
                    {
                        var err = identityResult.Errors.FirstOrDefault()?.Description;
                        return Result.Failure<PatientCreateResponseDto>(
                            new Error("User.CreateFailed", err ?? "Failed to create user"));
                    }

                    await _userManager.AddToRoleAsync(user, DefaultRoles.Patient.Name);

                    if (profileImage != null)
                    {
                        var uploadedFile = await _imageFileService.UploadAsync(profileImage, "uploads/patients");
                        user.ProfileImage = uploadedFile;
                    }

                    var mrn = $"MRN-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(10000, 99999)}";

                    var patient = new Patient
                    {
                        PatientId = Guid.NewGuid(),
                        MedicalRecordNumber = mrn,
                        UserId = user.Id,
                        Gender = request.Gender,
                        BloodType = request.BloodType,
                        SocialStatus = request.SocialStatus,
                        DateOfBirth = request.DateOfBirth,
                        NationalId = request.NationalId?.Trim(),
                        PassportNumber = request.PassportNumber?.Trim(),
                        Occupation = request.Occupation?.Trim(),
                        Address = request.Address?.Trim(),
                        City = request.City?.Trim(),
                        Governorate = request.Governorate?.Trim(),
                        Notes = request.Notes?.Trim()
                    };

                    await _context.Patients.AddAsync(patient, cancellationToken);

                    if (request.InitialBooking != null)
                    {
                        var appointment = new Appointment
                        {
                            Id = Guid.NewGuid(),
                            PatientId = patient.PatientId,
                            ClinicId = request.InitialBooking.ClinicId,
                            DoctorId = request.InitialBooking.DoctorId,
                            Type = request.InitialBooking.AppointmentType,
                            AppointmentDate = request.InitialBooking.AppointmentDate ?? DateTime.UtcNow,
                            Notes = request.InitialBooking.Notes
                        };
                        await _context.Appointments.AddAsync(appointment, cancellationToken);
                    }

                    await _context.SaveChangesAsync(cancellationToken);

                    if (transaction != null)
                    {
                        await transaction.CommitAsync(cancellationToken);
                    }

                    return Result.Success(new PatientCreateResponseDto(
                        patient.PatientId,
                        user.FullName,
                        user.PhoneNumber!,
                        user.Email,
                        patient.Address,
                        patient.Gender.ToString(),
                        patient.DateOfBirth,
                        patient.SocialStatus.ToString(),
                        patient.Notes,
                        user.ProfileImage?.FileName
                    ));
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                    }

                    var inner = ex.InnerException?.Message ?? ex.Message;
                    _logger.LogError(ex, "Error creating patient: {Error}", inner);

                    return Result.Failure<PatientCreateResponseDto>(
                        new Error("Patient.Create.Error", inner));
                }
            });
        }

        public async Task<Result<PatientResponseDto>> GetPatientByIdAsync(Guid id)
        {
            var p = await _context.Patients
                .Include(x => x.User).ThenInclude(x => x!.ProfileImage)
                .FirstOrDefaultAsync(x => x.PatientId == id);

            if (p == null) return Result.Failure<PatientResponseDto>(PatientErrors.NotFound);

            return Result.Success(
                new PatientResponseDto(
                    p.PatientId,
                    p.MedicalRecordNumber,
                    p.User?.FullName ?? string.Empty,
                    p.Gender,
                    p.DateOfBirth,
                    CalculateAge(p.DateOfBirth),
                    p.SocialStatus,
                    p.BloodType,
                    p.User?.PhoneNumber ?? string.Empty,
                    p.User?.Email ?? string.Empty,
                    p.NationalId,
                    p.PassportNumber,
                    p.Occupation,
                    p.Address,
                    p.City,
                    p.Governorate,
                    p.Notes,
                    p.User?.ProfileImage?.StoredFileName,
                    p.CreatedOn
                )
            );
        }

        public async Task<Result<PatientResponseDto?>> UpdatePatientAsync(Guid id, IFormFile? newProfileImage, PatientRequestDto request)
        {
            var p = await _context.Patients
                .Include(x => x.User)
                .ThenInclude(u => u!.ProfileImage)
                .FirstOrDefaultAsync(x => x.PatientId == id);

            if (p == null)
                return Result.Failure<PatientResponseDto?>(PatientErrors.NotFound);

            var trimmedEmail = request.Email.Trim();
            var trimmedPhone = request.PhoneNumber.Trim();
            var trimmedUserName = request.UserName?.Trim();
            var oldEmail = p.User?.Email;
            var emailChanged = p.User != null && !string.Equals(oldEmail, trimmedEmail, StringComparison.OrdinalIgnoreCase);

            string? targetUserName = null;
            if (p.User != null)
            {
                if (!string.IsNullOrWhiteSpace(trimmedUserName))
                {
                    targetUserName = trimmedUserName;
                }
                else if (emailChanged && string.Equals(p.User.UserName, oldEmail, StringComparison.OrdinalIgnoreCase))
                {
                    targetUserName = trimmedEmail;
                }
            }
            var userNameChanged = p.User != null &&
                !string.IsNullOrWhiteSpace(targetUserName) &&
                !string.Equals(p.User.UserName, targetUserName, StringComparison.OrdinalIgnoreCase);

            // Validate uniqueness BEFORE mutating Identity (SetEmailAsync/SetUserNameAsync persist immediately)
            if (p.User != null)
            {
                if (p.User.PhoneNumber != trimmedPhone &&
                    await _userManager.Users.AnyAsync(u => u.Id != p.User.Id && u.PhoneNumber == trimmedPhone))
                    return Result.Failure<PatientResponseDto?>(UserErrors.DuplicatePhoneNumber);

                if (emailChanged &&
                    await _userManager.FindByEmailAsync(trimmedEmail) is { } existingByEmail &&
                    existingByEmail.Id != p.User.Id)
                    return Result.Failure<PatientResponseDto?>(UserErrors.DuplicatedEmail);

                if (userNameChanged &&
                    await _userManager.FindByNameAsync(targetUserName!) is { } existingByName &&
                    existingByName.Id != p.User.Id)
                    return Result.Failure<PatientResponseDto?>(
                        new Error("User.DuplicateUserName", "This username is already taken.", StatusCodes.Status409Conflict));
            }

            if (!string.IsNullOrEmpty(request.NationalId) &&
                p.NationalId != request.NationalId &&
                await _context.Patients.AnyAsync(x => x.PatientId != id && x.NationalId == request.NationalId))
                return Result.Failure<PatientResponseDto?>(PatientErrors.DuplicateNationalId);

            if (!string.IsNullOrEmpty(request.PassportNumber) &&
                p.PassportNumber != request.PassportNumber &&
                await _context.Patients.AnyAsync(x => x.PatientId != id && x.PassportNumber == request.PassportNumber))
                return Result.Failure<PatientResponseDto?>(PatientMedicalErrors.DuplicatePassportNumber);

            if (p.User != null)
            {
                if (emailChanged)
                {
                    var wasEmailConfirmed = p.User.EmailConfirmed;
                    var setEmailResult = await _userManager.SetEmailAsync(p.User, trimmedEmail);
                    if (!setEmailResult.Succeeded)
                    {
                        var err = setEmailResult.Errors.FirstOrDefault()?.Description;
                        return Result.Failure<PatientResponseDto?>(
                            new Error("User.EmailUpdateFailed", err ?? "Failed to update email.", StatusCodes.Status400BadRequest));
                    }
                    p.User.EmailConfirmed = wasEmailConfirmed;
                }

                if (userNameChanged)
                {
                    var setUserNameResult = await _userManager.SetUserNameAsync(p.User, targetUserName!);
                    if (!setUserNameResult.Succeeded)
                    {
                        var err = setUserNameResult.Errors.FirstOrDefault()?.Description;
                        return Result.Failure<PatientResponseDto?>(
                            new Error("User.UserNameUpdateFailed", err ?? "Failed to update username.", StatusCodes.Status400BadRequest));
                    }
                }

                p.User.FullName = request.FullName.Trim();
                p.User.PhoneNumber = trimmedPhone;
            }

            p.Gender = request.Gender;
            p.BloodType = request.BloodType;
            p.SocialStatus = request.SocialStatus;
            p.DateOfBirth = request.DateOfBirth;
            p.NationalId = request.NationalId?.Trim();
            p.PassportNumber = request.PassportNumber?.Trim();
            p.Occupation = request.Occupation?.Trim();
            p.Address = request.Address?.Trim();
            p.City = request.City?.Trim();
            p.Governorate = request.Governorate?.Trim();
            p.Notes = request.Notes?.Trim();

            if (newProfileImage != null && p.User != null)
            {
                if (p.User.ProfileImage != null)
                {
                    _imageFileService.Delete(p.User.ProfileImage, "uploads/patients");
                }

                var uploadedFile = await _imageFileService.UploadAsync(newProfileImage, "uploads/patients");
                p.User.ProfileImage = uploadedFile;
            }

            await _context.SaveChangesAsync();

            return Result.Success<PatientResponseDto?>(
                new PatientResponseDto(
                    p.PatientId,
                    p.MedicalRecordNumber,
                    p.User?.FullName ?? string.Empty,
                    p.Gender,
                    p.DateOfBirth,
                    CalculateAge(p.DateOfBirth),
                    p.SocialStatus,
                    p.BloodType,
                    p.User?.PhoneNumber ?? string.Empty,
                    p.User?.Email ?? string.Empty,
                    p.NationalId,
                    p.PassportNumber,
                    p.Occupation,
                    p.Address,
                    p.City,
                    p.Governorate,
                    p.Notes,
                    p.User?.ProfileImage?.StoredFileName,
                    p.CreatedOn
                )
            );
        }

        public async Task<Result> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var p = await _context.Patients
                .Include(x => x.User).ThenInclude(u => u!.ProfileImage)
                .FirstOrDefaultAsync(x => x.PatientId == id, cancellationToken);

            if (p == null)
                return Result.Failure(PatientErrors.NotFound);

            if (p.User?.ProfileImage != null)
            {
                _imageFileService.Delete(p.User.ProfileImage, "uploads/patients");
            }

            p.IsDeleted = true;
            p.DeletedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result<PagedPatientResponse>> GetPatientsAsync(
            string? search,
            int page = 1,
            int pageSize = 10)
        {
            IQueryable<Patient> q = _context.Patients
                .Include(x => x.User);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();

                q = q.Where(x =>
                    (x.User != null && x.User.FullName.ToLower().Contains(s)) ||
                    (x.User != null && x.User.PhoneNumber != null && x.User.PhoneNumber.Contains(s)) ||
                    (x.NationalId != null && x.NationalId.Contains(s)) ||
                    (x.PassportNumber != null && x.PassportNumber.ToLower().Contains(s)) ||
                    x.MedicalRecordNumber.ToLower().Contains(s)
                );
            }

            int total = await q.CountAsync();

            var data = await q
                .OrderBy(x => x.User != null ? x.User.FullName : x.MedicalRecordNumber)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var list = data.Select(x => new PatientListResponseDto(
                x.PatientId,
                x.MedicalRecordNumber,
                x.User?.FullName ?? "Unknown",
                x.Gender,
                CalculateAge(x.DateOfBirth),
                x.BloodType,
                x.User?.PhoneNumber,
                x.NationalId,
                x.Address
            ));

            return Result.Success(new PagedPatientResponse(
                list,
                total,
                page,
                pageSize,
                (int)Math.Ceiling(total / (double)pageSize)
            ));
        }

        public async Task<Result<IEnumerable<ResponseAllAppointmentPatient>>> GetAllAppointmentsByPatientIdAsync(Guid patientId)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId))
                return Result.Failure<IEnumerable<ResponseAllAppointmentPatient>>(PatientErrors.NotFound);

            var appointments = await _context.Appointments
                .Where(a => a.PatientId == patientId)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            var result = appointments.Select(a => new ResponseAllAppointmentPatient
            {
                AppointmentId = a.Id,
                DoctorName = a.Doctor?.FullName ?? string.Empty,
                Specialization = a.Doctor?.Specialization ?? string.Empty,
                Date = a.AppointmentDate.Date,
                Time = a.AppointmentDate.TimeOfDay,
                VisitType = a.Type.ToString(),
                Status = a.Status.ToString(),
                PaymentStatus = "Pending"
            });

            return Result.Success(result);
        }

        public async Task<Result<IEnumerable<ResponsePatientInvoice>>> GetAllInvoicesByPatientIdAsync(Guid patientId)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId))
                return Result.Failure<IEnumerable<ResponsePatientInvoice>>(PatientErrors.NotFound);

            var invoices = await _context.Invoices
                .Where(i => i.PatientId == patientId)
                .OrderByDescending(i => i.CreatedOn)
                .ToListAsync();

            var result = invoices.Select(i => new ResponsePatientInvoice
            {
                InvoiceNumber = i.InvoiceNumber,
                InvoiceDate = i.CreatedOn.ToString("yyyy-MM-dd"),
                FinalAmount = i.FinalAmountEGP,
                PaidAmount = i.PaidAmountEGP,
                RemainingAmount = i.FinalAmountEGP - i.PaidAmountEGP,
                Status = i.Status.ToString()
            });

            return Result.Success(result);
        }

        public async Task<Result<IEnumerable<ResponsePatientStay>>> GetAllStaysByPatientIdAsync(Guid patientId)
        {
            if (!await _context.Patients.AnyAsync(p => p.PatientId == patientId))
                return Result.Failure<IEnumerable<ResponsePatientStay>>(PatientErrors.NotFound);

            var stays = await _context.Stays
                .Where(s => s.PatientId == patientId)
                .OrderByDescending(s => s.StartDate)
                .ToListAsync();

            var result = stays.Select(s => new ResponsePatientStay
            {
                RoomBed = s.RoomBed,
                CheckInDate = s.StartDate.ToString("yyyy-MM-dd"),
                CheckOutDate = s.EndDate.HasValue ? s.EndDate.Value.ToString("yyyy-MM-dd") : string.Empty,
                TotalCost = 0
            });

            return Result.Success(result);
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

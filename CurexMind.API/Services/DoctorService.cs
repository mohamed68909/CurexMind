using CurexMind.API.Abstractions;
using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Clinic.Respones;
using CurexMind.API.Contracts.Doctors.Requests;
using CurexMind.API.Contracts.Doctors.Respones;
using CurexMind.API.Contracts.Review.Requests;
using CurexMind.API.Contracts.Review.Respones;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<DoctorService> _logger;
        private readonly IImageFileService _imageFileService;

        public DoctorService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<DoctorService> logger,
            IImageFileService imageFileService)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
            _imageFileService = imageFileService;
        }

        public async Task<Result<DoctorDetailsResponse>> CreateAsync(
            CreateDoctorRequest request,
            CancellationToken cancellationToken = default)
        {
            var isInMemory = _context.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = isInMemory ? null : await _context.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    var clinic = await _context.Clinics.FindAsync([request.ClinicId], cancellationToken);
                    if (clinic == null)
                        return Result.Failure<DoctorDetailsResponse>(DoctorErrors.ClinicNotFound);

                    if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber, cancellationToken))
                        return Result.Failure<DoctorDetailsResponse>(UserErrors.DuplicatePhoneNumber);

                    if (!string.IsNullOrEmpty(request.Email) &&
                        await _userManager.FindByEmailAsync(request.Email) != null)
                        return Result.Failure<DoctorDetailsResponse>(UserErrors.DuplicatedEmail);

                    var licenseExists = await _context.Doctors
                        .AnyAsync(d => d.LicenseNumber.ToLower() == request.LicenseNumber.Trim().ToLower(), cancellationToken);

                    if (licenseExists)
                        return Result.Failure<DoctorDetailsResponse>(DoctorErrors.DuplicateLicenseNumber);

                    var user = new ApplicationUser
                    {
                        FullName = request.FullName.Trim(),
                        Email = request.Email.Trim(),
                        UserName = request.UserName.Trim(),
                        PhoneNumber = request.PhoneNumber.Trim(),
                        ClinicId = request.ClinicId,
                        EmailConfirmed = true
                    };

                    var identityResult = await _userManager.CreateAsync(user, request.Password);
                    if (!identityResult.Succeeded)
                    {
                        var msg = identityResult.Errors.FirstOrDefault()?.Description;
                        return Result.Failure<DoctorDetailsResponse>(new Error("Doctor.UserCreateFailed", msg!));
                    }

                    var roleResult = await _userManager.AddToRoleAsync(user, DefaultRoles.Doctor.Name);
                    if (!roleResult.Succeeded)
                    {
                        var msg = roleResult.Errors.FirstOrDefault()?.Description;
                        return Result.Failure<DoctorDetailsResponse>(new Error("Doctor.RoleAssignFailed", msg!));
                    }

                    if (request.ProfileImage != null)
                    {
                        var uploaded = await _imageFileService.UploadAsync(request.ProfileImage, "uploads/doctors");
                        user.ProfileImage = uploaded;
                    }

                    var doctor = new Doctor
                    {
                        Id = Guid.NewGuid(),
                        ClinicId = request.ClinicId,
                        FullName = request.FullName.Trim(),
                        UserId = user.Id,
                        Specialization = request.Specialization.Trim(),
                        SubSpecialty = request.SubSpecialty?.Trim(),
                        LicenseNumber = request.LicenseNumber.Trim(),
                        Qualifications = request.Qualifications.Trim(),
                        Certifications = request.Certifications.Trim(),
                        Gender = request.Gender,
                        YearsOfExperience = request.YearsOfExperience,
                        ConsultationDurationMinutes = request.ConsultationDurationMinutes > 0 ? request.ConsultationDurationMinutes : 30,
                        Languages = request.Languages.Trim(),
                        Bio = request.Bio.Trim(),
                        Price = request.Price
                    };

                    await _context.Doctors.AddAsync(doctor, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);

                    if (transaction != null)
                    {
                        await transaction.CommitAsync(cancellationToken);
                    }

                    return Result.Success(new DoctorDetailsResponse
                    {
                        Id = doctor.Id,
                        FullName = doctor.FullName,
                        Specialization = doctor.Specialization,
                        SubSpecialty = doctor.SubSpecialty,
                        LicenseNumber = doctor.LicenseNumber,
                        Qualifications = doctor.Qualifications,
                        Certifications = doctor.Certifications,
                        Gender = doctor.Gender,
                        ConsultationDurationMinutes = doctor.ConsultationDurationMinutes,
                        ClinicId = doctor.ClinicId,
                        ClinicName = clinic.Name,
                        YearsOfExperience = doctor.YearsOfExperience,
                        Languages = doctor.Languages,
                        ProfileImageUrl = user.ProfileImage?.StoredFileName,
                        Bio = doctor.Bio,
                        Price = doctor.Price
                    });
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                    }

                    _logger.LogError(ex, "Error creating doctor");

                    return Result.Failure<DoctorDetailsResponse>(
                        new Error("Doctor.CreateFailed", ex.Message));
                }
            });
        }

        public async Task<Result<DoctorDetailsResponse>> GetAsync(Guid id, CancellationToken ct = default)
        {
            var doctor = await _context.Doctors
                .AsNoTracking()
                .Include(d => d.Clinic)
                .Include(d => d.User)
                    .ThenInclude(u => u.ProfileImage)
                .Include(d => d.Reviews)
                    .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (doctor == null)
                return Result.Failure<DoctorDetailsResponse>(DoctorErrors.NotFound);

            var reviewsCount = doctor.Reviews.Count;
            var avgRating = reviewsCount > 0 ? Math.Round(doctor.Reviews.Average(r => r.Rating), 1) : 4.8;

            return Result.Success(new DoctorDetailsResponse
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                Specialization = doctor.Specialization,
                SubSpecialty = doctor.SubSpecialty,
                LicenseNumber = doctor.LicenseNumber,
                Qualifications = doctor.Qualifications,
                Certifications = doctor.Certifications,
                Gender = doctor.Gender,
                ConsultationDurationMinutes = doctor.ConsultationDurationMinutes,
                ClinicId = doctor.ClinicId,
                ClinicName = doctor.Clinic?.Name ?? "عيادة CurexMind",
                YearsOfExperience = doctor.YearsOfExperience,
                Languages = doctor.Languages,
                Bio = doctor.Bio,
                Price = doctor.Price,
                Rating = avgRating,
                ReviewsCount = reviewsCount,
                ProfileImageUrl = doctor.User?.ProfileImage?.StoredFileName,
                Reviews = doctor.Reviews.Select(r => new ReviewResponse
                {
                    Id = r.Id,
                    PatientName = r.User?.FullName ?? "مريض",
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToList()
            });
        }

        public async Task<Result<PagedDoctorResponse>> GetAll(int page = 1, int pageSize = 10, string? search = null, CancellationToken ct = default)
        {
            var query = _context.Doctors
                .AsNoTracking()
                .Where(d => !d.IsDeleted);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();
                query = query.Where(d => 
                    d.FullName.ToLower().Contains(searchLower) ||
                    d.Specialization.ToLower().Contains(searchLower) ||
                    (d.Clinic != null && d.Clinic.Name.ToLower().Contains(searchLower)));
            }

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderBy(d => d.FullName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new DoctorListResponse
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    Specialization = d.Specialization,
                    ClinicName = d.Clinic != null ? d.Clinic.Name : string.Empty,
                    ProfileImageUrl = d.User != null && d.User.ProfileImage != null ? d.User.ProfileImage.StoredFileName : string.Empty,
                    Price = d.Price,
                    ReviewsCount = d.Reviews.Count,
                    Rating = d.Reviews.Any() ? Math.Round(d.Reviews.Average(r => r.Rating), 1) : 4.8
                })
                .ToListAsync(ct);

            var response = new PagedDoctorResponse(
                Data: data,
                TotalCount: totalCount,
                Page: page,
                PageSize: pageSize,
                TotalPages: (int)Math.Ceiling(totalCount / (double)pageSize)
            );

            return Result.Success(response);
        }

        public async Task<Result<DoctorDetailsResponse>> UpdateAsync(
            Guid id,
            UpdateDoctorRequest request,
            CancellationToken ct = default)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .ThenInclude(u => u!.ProfileImage)
                .Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (doctor == null)
                return Result.Failure<DoctorDetailsResponse>(DoctorErrors.NotFound);

            var user = doctor.User;

            if (user != null)
            {
                var trimmedEmail = request.Email.Trim();
                var trimmedPhone = request.PhoneNumber.Trim();
                var oldEmail = user.Email;
                var emailChanged = !string.Equals(oldEmail, trimmedEmail, StringComparison.OrdinalIgnoreCase);

                // Validate Email/Phone before mutating Identity
                if (user.PhoneNumber != trimmedPhone &&
                    await _userManager.Users.AnyAsync(x => x.Id != user.Id && x.PhoneNumber == trimmedPhone, ct))
                    return Result.Failure<DoctorDetailsResponse>(UserErrors.DuplicatePhoneNumber);

                if (emailChanged &&
                    await _userManager.FindByEmailAsync(trimmedEmail) is { } existingByEmail &&
                    existingByEmail.Id != user.Id)
                    return Result.Failure<DoctorDetailsResponse>(UserErrors.DuplicatedEmail);

                if (emailChanged)
                {
                    var wasEmailConfirmed = user.EmailConfirmed;
                    var setEmailResult = await _userManager.SetEmailAsync(user, trimmedEmail);
                    if (!setEmailResult.Succeeded)
                    {
                        var err = setEmailResult.Errors.FirstOrDefault()?.Description;
                        return Result.Failure<DoctorDetailsResponse>(
                            new Error("User.EmailUpdateFailed", err ?? "Failed to update email.", StatusCodes.Status400BadRequest));
                    }
                    user.EmailConfirmed = wasEmailConfirmed;

                    if (string.Equals(user.UserName, oldEmail, StringComparison.OrdinalIgnoreCase))
                    {
                        var existingByName = await _userManager.FindByNameAsync(trimmedEmail);
                        if (existingByName == null || existingByName.Id == user.Id)
                        {
                            var setUserNameResult = await _userManager.SetUserNameAsync(user, trimmedEmail);
                            if (!setUserNameResult.Succeeded)
                            {
                                var err = setUserNameResult.Errors.FirstOrDefault()?.Description;
                                return Result.Failure<DoctorDetailsResponse>(
                                    new Error("User.UserNameUpdateFailed", err ?? "Failed to update username.", StatusCodes.Status400BadRequest));
                            }
                        }
                    }
                }

                user.FullName = request.FullName.Trim();
                user.PhoneNumber = trimmedPhone;
                user.ClinicId = request.ClinicId;
            }

            doctor.FullName = request.FullName.Trim();
            doctor.Specialization = request.Specialization.Trim();
            doctor.SubSpecialty = request.SubSpecialty?.Trim();
            if (!string.IsNullOrWhiteSpace(request.LicenseNumber))
            {
                doctor.LicenseNumber = request.LicenseNumber.Trim();
            }
            doctor.Qualifications = request.Qualifications.Trim();
            doctor.Certifications = request.Certifications.Trim();
            doctor.Gender = request.Gender;
            doctor.YearsOfExperience = request.YearsOfExperience;
            doctor.ConsultationDurationMinutes = request.ConsultationDurationMinutes > 0 ? request.ConsultationDurationMinutes : 30;
            doctor.Languages = request.Languages.Trim();
            doctor.Bio = request.Bio.Trim();
            doctor.Price = request.Price;
            doctor.ClinicId = request.ClinicId;

            // Update image
            if (request.NewProfileImage != null && user != null)
            {
                if (user.ProfileImage != null)
                    _imageFileService.Delete(user.ProfileImage, "uploads/doctors");

                var uploaded = await _imageFileService.UploadAsync(request.NewProfileImage, "uploads/doctors");
                user.ProfileImage = uploaded;
            }

            await _context.SaveChangesAsync(ct);

            return Result.Success(new DoctorDetailsResponse
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                Specialization = doctor.Specialization,
                SubSpecialty = doctor.SubSpecialty,
                LicenseNumber = doctor.LicenseNumber,
                Qualifications = doctor.Qualifications,
                Certifications = doctor.Certifications,
                Gender = doctor.Gender,
                ConsultationDurationMinutes = doctor.ConsultationDurationMinutes,
                ClinicId = doctor.ClinicId,
                ClinicName = doctor.Clinic?.Name,
                YearsOfExperience = doctor.YearsOfExperience,
                Languages = doctor.Languages,
                Price = doctor.Price,
                Bio = doctor.Bio,
                ProfileImageUrl = user?.ProfileImage?.StoredFileName
            });
        }

        public async Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var doc = await _context.Doctors
                .Include(d => d.User).ThenInclude(u => u.ProfileImage)
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (doc == null)
                return Result.Failure<bool>(DoctorErrors.NotFound);

            if (doc.User?.ProfileImage != null)
                _imageFileService.Delete(doc.User.ProfileImage, "uploads/doctors");

            doc.IsDeleted = true;
            doc.DeletedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            return Result.Success(true);
        }

        public async Task<Result<AddReviewResponse>> AddReview(Guid doctorId, string userId, AddReviewRequest request, CancellationToken cancellationToken = default)
        {
            var doctor = await _context.Doctors.FindAsync([doctorId], cancellationToken);
            if (doctor == null)
                return Result.Failure<AddReviewResponse>(DoctorErrors.NotFound);

            var alreadyReviewed = await _context.Reviews
                .AnyAsync(r => r.DoctorId == doctorId && r.UserId == userId, cancellationToken);

            if (alreadyReviewed)
                return Result.Failure<AddReviewResponse>(ReviewErrors.AlreadyReviewed);

            var review = new Review
            {
                Id = Guid.NewGuid(),
                DoctorId = doctorId,
                UserId = userId,
                ClinicId = doctor.ClinicId,
                Rating = request.Rating,
                Comment = request.Comment,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Reviews.AddAsync(review, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new AddReviewResponse
            {
                ReviewId = review.Id
            });
        }
    }
}
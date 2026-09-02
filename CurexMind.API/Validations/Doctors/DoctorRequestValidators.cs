using CurexMind.API.Contracts.Doctors.Requests;
using CurexMind.API.Contracts.Review.Requests;
using CurexMind.API.Settings;
using FluentValidation;

namespace CurexMind.API.Validations.Doctors
{
    public class CreateDoctorRequestValidator : AbstractValidator<CreateDoctorRequest>
    {
        public CreateDoctorRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150).WithMessage("Full name must not exceed 150 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$").WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Username is required.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .Matches(CurexMind.API.Abstractions.Consts.RegexPatterns.Password)
                .WithMessage("Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");

            RuleFor(x => x.LicenseNumber)
                .NotEmpty().WithMessage("Medical License Number is required.")
                .MaximumLength(100).WithMessage("License number cannot exceed 100 characters.");

            RuleFor(x => x.Qualifications)
                .MaximumLength(500).WithMessage("Qualifications cannot exceed 500 characters.");

            RuleFor(x => x.Certifications)
                .MaximumLength(500).WithMessage("Certifications cannot exceed 500 characters.");

            RuleFor(x => x.Specialization)
                .NotEmpty().WithMessage("Specialization is required.");

            RuleFor(x => x.ConsultationDurationMinutes)
                .InclusiveBetween(5, 180).WithMessage("Consultation duration must be between 5 and 180 minutes.");

            RuleFor(x => x.ClinicId)
                .NotEmpty().WithMessage("Clinic is required.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.");

            // Validate profile image only if provided
            When(x => x.ProfileImage != null, () =>
            {
                RuleFor(x => x.ProfileImage!)
                    .Must(f => f.Length <= FileSettings.ImageSettings.MaxSizeInBytes)
                    .WithMessage($"Profile image must not exceed {FileSettings.ImageSettings.MaxSizeInMB} MB.")
                    .Must(f =>
                    {
                        using var binary = new BinaryReader(f.OpenReadStream());
                        var sig = BitConverter.ToString(binary.ReadBytes(2));
                        return FileSettings.ImageSettings.AllowedSignatures
                            .Any(s => s.Equals(sig, StringComparison.OrdinalIgnoreCase));
                    })
                    .WithMessage("Profile image must be a valid PNG, JPEG, GIF, or BMP file.");
            });
        }
    }

    public class UpdateDoctorRequestValidator : AbstractValidator<UpdateDoctorRequest>
    {
        public UpdateDoctorRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150).WithMessage("Full name must not exceed 150 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$").WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.LicenseNumber)
                .NotEmpty().WithMessage("Medical License Number is required.")
                .MaximumLength(100).WithMessage("License number cannot exceed 100 characters.");

            RuleFor(x => x.Qualifications)
                .MaximumLength(500).WithMessage("Qualifications cannot exceed 500 characters.");

            RuleFor(x => x.Certifications)
                .MaximumLength(500).WithMessage("Certifications cannot exceed 500 characters.");

            RuleFor(x => x.Specialization)
                .NotEmpty().WithMessage("Specialization is required.");

            RuleFor(x => x.ConsultationDurationMinutes)
                .InclusiveBetween(5, 180).WithMessage("Consultation duration must be between 5 and 180 minutes.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.");

            // Validate new profile image only if provided
            When(x => x.NewProfileImage != null, () =>
            {
                RuleFor(x => x.NewProfileImage!)
                    .Must(f => f.Length <= FileSettings.ImageSettings.MaxSizeInBytes)
                    .WithMessage($"Profile image must not exceed {FileSettings.ImageSettings.MaxSizeInMB} MB.")
                    .Must(f =>
                    {
                        using var binary = new BinaryReader(f.OpenReadStream());
                        var sig = BitConverter.ToString(binary.ReadBytes(2));
                        return FileSettings.ImageSettings.AllowedSignatures
                            .Any(s => s.Equals(sig, StringComparison.OrdinalIgnoreCase));
                    })
                    .WithMessage("Profile image must be a valid PNG, JPEG, GIF, or BMP file.");
            });
        }
    }

    public class AddReviewRequestValidator : AbstractValidator<AddReviewRequest>
    {
        public AddReviewRequestValidator()
        {
            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5 stars.");

            RuleFor(x => x.Comment)
                .MaximumLength(500).WithMessage("Comment must not exceed 500 characters.");
        }
    }
}

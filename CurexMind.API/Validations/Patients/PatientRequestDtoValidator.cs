using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Settings;
using FluentValidation;

namespace CurexMind.API.Validations.Patients
{
    public class PatientRequestDtoValidator : AbstractValidator<PatientRequestDto>
    {
        public PatientRequestDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150).WithMessage("Full name must not exceed 150 characters.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Username is required.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$").WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x)
                .Must(p => !string.IsNullOrWhiteSpace(p.NationalId) || !string.IsNullOrWhiteSpace(p.PassportNumber))
                .WithMessage("Either a valid 14-digit National ID or a Passport Number is required.");

            When(x => !string.IsNullOrWhiteSpace(x.NationalId), () =>
            {
                RuleFor(x => x.NationalId!)
                    .Length(14).WithMessage("National ID must be exactly 14 digits.")
                    .Matches("^[0-9]+$").WithMessage("National ID must contain digits only.");
            });

            When(x => !string.IsNullOrWhiteSpace(x.PassportNumber), () =>
            {
                RuleFor(x => x.PassportNumber!)
                    .MaximumLength(50).WithMessage("Passport Number cannot exceed 50 characters.");
            });

            RuleFor(x => x.DateOfBirth)
                .LessThan(DateTime.UtcNow).WithMessage("Date of birth must be in the past.")
                .GreaterThan(DateTime.UtcNow.AddYears(-120)).WithMessage("Date of birth is not valid.");

            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("Valid gender is required.");

            RuleFor(x => x.BloodType)
                .IsInEnum().WithMessage("Valid blood type is required.");

            RuleFor(x => x.SocialStatus)
                .IsInEnum().WithMessage("Valid social status is required.");

            RuleFor(x => x.Occupation)
                .MaximumLength(100).WithMessage("Occupation cannot exceed 100 characters.");

            RuleFor(x => x.Address)
                .MaximumLength(300).WithMessage("Address cannot exceed 300 characters.");

            RuleFor(x => x.City)
                .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

            RuleFor(x => x.Governorate)
                .MaximumLength(100).WithMessage("Governorate cannot exceed 100 characters.");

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
}

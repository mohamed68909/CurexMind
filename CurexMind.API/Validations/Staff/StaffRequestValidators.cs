using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Contracts.Staff.Requests;
using FluentValidation;

namespace CurexMind.API.Validations.Staff
{
    public class CreateStaffRequestValidator : AbstractValidator<CreateStaffRequest>
    {
        private static readonly string[] AllowedRoles =
        [
            DefaultRoles.Admin.Name,
            DefaultRoles.Manager.Name,
            DefaultRoles.Doctor.Name,
            DefaultRoles.Receptionist.Name,
            DefaultRoles.Nurse.Name,
            DefaultRoles.LabTechnician.Name,
            DefaultRoles.Pharmacist.Name,
            DefaultRoles.Accountant.Name
        ];

        public CreateStaffRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150).WithMessage("Full name cannot exceed 150 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Username is required.")
                .MinimumLength(3).WithMessage("Username must be at least 3 characters.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$").WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#])[A-Za-z\d@$!%*?&#]{8,}$")
                .WithMessage("Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one number, and one special character.");

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Role is required.")
                .Must(r => AllowedRoles.Contains(r, StringComparer.OrdinalIgnoreCase))
                .WithMessage($"Role must be one of: {string.Join(", ", AllowedRoles)}");
        }
    }

    public class UpdateStaffRequestValidator : AbstractValidator<UpdateStaffRequest>
    {
        private static readonly string[] AllowedRoles =
        [
            DefaultRoles.Admin.Name,
            DefaultRoles.Manager.Name,
            DefaultRoles.Doctor.Name,
            DefaultRoles.Receptionist.Name,
            DefaultRoles.Nurse.Name,
            DefaultRoles.LabTechnician.Name,
            DefaultRoles.Pharmacist.Name,
            DefaultRoles.Accountant.Name
        ];

        public UpdateStaffRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150).WithMessage("Full name cannot exceed 150 characters.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$").WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Role is required.")
                .Must(r => AllowedRoles.Contains(r, StringComparer.OrdinalIgnoreCase))
                .WithMessage($"Role must be one of: {string.Join(", ", AllowedRoles)}");
        }
    }
}

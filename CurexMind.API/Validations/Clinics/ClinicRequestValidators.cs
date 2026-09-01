using CurexMind.API.Contracts.Clinic.Requests;
using FluentValidation;

namespace CurexMind.API.Validations.Clinics
{
    public class CreateClinicRequestValidator : AbstractValidator<CreateClinicRequest>
    {
        public CreateClinicRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Clinic branch name is required.")
                .MaximumLength(100).WithMessage("Clinic name cannot exceed 100 characters.");

            RuleFor(x => x.Location)
                .NotEmpty().WithMessage("Location/Address is required.")
                .MaximumLength(255).WithMessage("Location cannot exceed 255 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

            RuleFor(x => x.PhoneNumber)
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                .WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.Email)
                .EmailAddress()
                .When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Invalid email format.");
        }
    }

    public class UpdateClinicRequestValidator : AbstractValidator<UpdateClinicRequest>
    {
        public UpdateClinicRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Clinic branch name is required.")
                .MaximumLength(100).WithMessage("Clinic name cannot exceed 100 characters.");

            RuleFor(x => x.Location)
                .NotEmpty().WithMessage("Location/Address is required.")
                .MaximumLength(255).WithMessage("Location cannot exceed 255 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

            RuleFor(x => x.PhoneNumber)
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                .WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.Email)
                .EmailAddress()
                .When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Invalid email format.");
        }
    }
}

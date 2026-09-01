using CurexMind.API.Contracts.ReceptionistWorkflow;
using FluentValidation;

namespace CurexMind.API.Validations.ReceptionistWorkflow
{
    public class QuickWalkInPatientRequestValidator : AbstractValidator<QuickWalkInPatientRequest>
    {
        public QuickWalkInPatientRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150).WithMessage("Full name cannot exceed 150 characters.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$").WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("Valid gender is required.");

            RuleFor(x => x.DateOfBirth)
                .LessThan(DateTime.UtcNow).WithMessage("Date of birth must be in the past.");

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
        }
    }

    public class CollectFrontDeskFeeRequestValidator : AbstractValidator<CollectFrontDeskFeeRequest>
    {
        public CollectFrontDeskFeeRequestValidator()
        {
            RuleFor(x => x.InvoiceId).NotEmpty().WithMessage("Invoice ID is required.");
            RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Payment amount must be greater than zero.");
            RuleFor(x => x.PaymentMethod).IsInEnum().WithMessage("Valid payment method is required.");
            RuleFor(x => x.Notes).MaximumLength(500);
        }
    }

    public class OpenCashDrawerShiftRequestValidator : AbstractValidator<OpenCashDrawerShiftRequest>
    {
        public OpenCashDrawerShiftRequestValidator()
        {
            RuleFor(x => x.OpeningBalance).GreaterThanOrEqualTo(0).WithMessage("Opening cash balance cannot be negative.");
            RuleFor(x => x.Notes).MaximumLength(500);
        }
    }

    public class CloseCashDrawerShiftRequestValidator : AbstractValidator<CloseCashDrawerShiftRequest>
    {
        public CloseCashDrawerShiftRequestValidator()
        {
            RuleFor(x => x.ActualClosingCash).GreaterThanOrEqualTo(0).WithMessage("Actual closing cash count cannot be negative.");
            RuleFor(x => x.Notes).MaximumLength(500);
        }
    }
}

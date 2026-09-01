using CurexMind.API.Contracts.MedicalRecords;
using FluentValidation;

namespace CurexMind.API.Validations.MedicalRecords
{
    public class CreatePatientRiskAlertRequestValidator : AbstractValidator<CreatePatientRiskAlertRequest>
    {
        public CreatePatientRiskAlertRequestValidator()
        {
            RuleFor(x => x.AlertType).IsInEnum().WithMessage("Valid risk alert type is required.");
            RuleFor(x => x.Severity).IsInEnum().WithMessage("Valid severity is required.");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Alert description is required.")
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
        }
    }

    public class ResolvePatientRiskAlertRequestValidator : AbstractValidator<ResolvePatientRiskAlertRequest>
    {
        public ResolvePatientRiskAlertRequestValidator()
        {
            RuleFor(x => x.ResolutionNotes)
                .NotEmpty().WithMessage("Resolution notes are required.")
                .MaximumLength(500).WithMessage("Resolution notes cannot exceed 500 characters.");
        }
    }
}

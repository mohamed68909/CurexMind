using CurexMind.API.Contracts.Emergency;
using FluentValidation;

namespace CurexMind.API.Validations.Emergency
{
    public class RegisterEmergencyVisitRequestValidator : AbstractValidator<RegisterEmergencyVisitRequest>
    {
        public RegisterEmergencyVisitRequestValidator()
        {
            RuleFor(x => x.ChiefComplaint).NotEmpty().MaximumLength(1000).WithMessage("Chief complaint is required.");
            RuleFor(x => x.ArrivalMode).NotEmpty().MaximumLength(100).WithMessage("Arrival mode is required.");
            RuleFor(x => x.BayType).IsInEnum().WithMessage("Valid emergency bay type is required.");
        }
    }

    public class RecordTriageAssessmentRequestValidator : AbstractValidator<RecordTriageAssessmentRequest>
    {
        public RecordTriageAssessmentRequestValidator()
        {
            RuleFor(x => x.EsiLevel).IsInEnum().WithMessage("Valid ESI triage level is required.");
            RuleFor(x => x.PainScore0to10).InclusiveBetween(0, 10).When(x => x.PainScore0to10.HasValue).WithMessage("Pain score must be between 0 and 10.");
            RuleFor(x => x.GlasgowComaScaleGcs).InclusiveBetween(3, 15).When(x => x.GlasgowComaScaleGcs.HasValue).WithMessage("GCS must be between 3 and 15.");
        }
    }

    public class CreateStatOrderRequestValidator : AbstractValidator<CreateStatOrderRequest>
    {
        public CreateStatOrderRequestValidator()
        {
            RuleFor(x => x.OrderType).IsInEnum().WithMessage("Valid emergency order type is required.");
            RuleFor(x => x.Description).NotEmpty().MaximumLength(1000).WithMessage("Order description is required.");
        }
    }

    public class ActivateEmergencyCodeRequestValidator : AbstractValidator<ActivateEmergencyCodeRequest>
    {
        public ActivateEmergencyCodeRequestValidator()
        {
            RuleFor(x => x.CodeType).IsInEnum().WithMessage("Valid emergency code type is required.");
            RuleFor(x => x.CprCyclesCount).GreaterThanOrEqualTo(0).WithMessage("CPR cycles count must be 0 or greater.");
            RuleFor(x => x.DefibrillationShocksCount).GreaterThanOrEqualTo(0).WithMessage("Defibrillation shocks count must be 0 or greater.");
            RuleFor(x => x.EpinephrineDosesCount).GreaterThanOrEqualTo(0).WithMessage("Epinephrine doses count must be 0 or greater.");
        }
    }

    public class ExecuteDispositionRequestValidator : AbstractValidator<ExecuteDispositionRequest>
    {
        public ExecuteDispositionRequestValidator()
        {
            RuleFor(x => x.DispositionType).IsInEnum().WithMessage("Valid emergency disposition type is required.");
        }
    }
}

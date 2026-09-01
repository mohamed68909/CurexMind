using CurexMind.API.Contracts.Surgery;
using FluentValidation;

namespace CurexMind.API.Validations.Surgery
{
    public class BookSurgeryRequestValidator : AbstractValidator<BookSurgeryRequest>
    {
        public BookSurgeryRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.RoomId).NotEmpty().WithMessage("OR Theater Room ID is required.");
            RuleFor(x => x.LeadSurgeonId).NotEmpty().WithMessage("Lead Surgeon ID is required.");
            RuleFor(x => x.ProcedureName).NotEmpty().MaximumLength(300).WithMessage("Procedure name is required.");
            RuleFor(x => x.ScheduledStartTime).NotEmpty().WithMessage("Scheduled start time is required.");
            RuleFor(x => x.ScheduledEndTime)
                .NotEmpty().WithMessage("Scheduled end time is required.")
                .GreaterThan(x => x.ScheduledStartTime).WithMessage("Scheduled end time must be after start time.");
        }
    }

    public class CreatePreOpEvaluationRequestValidator : AbstractValidator<CreatePreOpEvaluationRequest>
    {
        public CreatePreOpEvaluationRequestValidator()
        {
            RuleFor(x => x.AsaScore).IsInEnum().WithMessage("Valid ASA physical status score is required.");
            RuleFor(x => x.MallampatiScore).IsInEnum().WithMessage("Valid Mallampati airway classification is required.");
            RuleFor(x => x.AnesthesiaPlan).IsInEnum().WithMessage("Valid anesthesia plan is required.");
            RuleFor(x => x.NpoStatusHours).GreaterThanOrEqualTo(0).WithMessage("NPO fasting hours must be 0 or greater.");
        }
    }

    public class CreateIntraOpLogRequestValidator : AbstractValidator<CreateIntraOpLogRequest>
    {
        public CreateIntraOpLogRequestValidator()
        {
            RuleFor(x => x.IncisionTime).NotEmpty().WithMessage("Incision time is required.");
            RuleFor(x => x.ClosureTime).GreaterThanOrEqualTo(x => x.IncisionTime).WithMessage("Closure time must be after or equal to incision time.");
            RuleFor(x => x.SurgicalFindings).NotEmpty().MaximumLength(4000).WithMessage("Surgical findings narrative is required.");
            RuleFor(x => x.EstimatedBloodLossMl).GreaterThanOrEqualTo(0).WithMessage("Blood loss must be 0 or greater.");
        }
    }

    public class CreatePacuRecordRequestValidator : AbstractValidator<CreatePacuRecordRequest>
    {
        public CreatePacuRecordRequestValidator()
        {
            RuleFor(x => x.ActivityScore).InclusiveBetween(0, 2).WithMessage("Activity score must be between 0 and 2.");
            RuleFor(x => x.RespirationScore).InclusiveBetween(0, 2).WithMessage("Respiration score must be between 0 and 2.");
            RuleFor(x => x.CirculationScore).InclusiveBetween(0, 2).WithMessage("Circulation score must be between 0 and 2.");
            RuleFor(x => x.ConsciousnessScore).InclusiveBetween(0, 2).WithMessage("Consciousness score must be between 0 and 2.");
            RuleFor(x => x.O2SaturationScore).InclusiveBetween(0, 2).WithMessage("O2 saturation score must be between 0 and 2.");
            RuleFor(x => x.DischargeDestination).IsInEnum().WithMessage("Valid discharge destination is required.");
        }
    }

    public class CreateOperativeReportRequestValidator : AbstractValidator<CreateOperativeReportRequest>
    {
        public CreateOperativeReportRequestValidator()
        {
            RuleFor(x => x.PreOpDiagnosis).NotEmpty().MaximumLength(500).WithMessage("Pre-operative diagnosis is required.");
            RuleFor(x => x.PostOpDiagnosis).NotEmpty().MaximumLength(500).WithMessage("Post-operative diagnosis is required.");
            RuleFor(x => x.ProcedureDescription).NotEmpty().MaximumLength(4000).WithMessage("Procedure description is required.");
        }
    }

    public class AddSurgicalConsumableRequestValidator : AbstractValidator<AddSurgicalConsumableRequest>
    {
        public AddSurgicalConsumableRequestValidator()
        {
            RuleFor(x => x.ItemName).NotEmpty().MaximumLength(200).WithMessage("Consumable item name is required.");
            RuleFor(x => x.Category).IsInEnum().WithMessage("Valid consumable category is required.");
            RuleFor(x => x.QuantityUsed).GreaterThan(0).WithMessage("Quantity used must be at least 1.");
            RuleFor(x => x.UnitCostEGP).GreaterThanOrEqualTo(0).WithMessage("Unit cost must be 0 or greater.");
        }
    }
}

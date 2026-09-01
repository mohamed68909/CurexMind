using CurexMind.API.Contracts.Laboratory;
using FluentValidation;

namespace CurexMind.API.Validations.Laboratory
{
    public class CollectSpecimenRequestValidator : AbstractValidator<CollectSpecimenRequest>
    {
        public CollectSpecimenRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.SpecimenType).IsInEnum().WithMessage("Valid specimen type is required.");
            RuleFor(x => x.CollectionTube).NotEmpty().MaximumLength(100).WithMessage("Collection tube description is required.");
        }
    }

    public class RejectSpecimenRequestValidator : AbstractValidator<RejectSpecimenRequest>
    {
        public RejectSpecimenRequestValidator()
        {
            RuleFor(x => x.RejectionReason).IsInEnum().WithMessage("Valid rejection reason is required.");
            RuleFor(x => x.RejectionNotes).NotEmpty().MaximumLength(500).WithMessage("Rejection notes are required.");
        }
    }

    public class EnterLabParameterResultRequestValidator : AbstractValidator<EnterLabParameterResultRequest>
    {
        public EnterLabParameterResultRequestValidator()
        {
            RuleFor(x => x.ParameterCode).NotEmpty().MaximumLength(50).WithMessage("Parameter code is required.");
            RuleFor(x => x.ParameterName).NotEmpty().MaximumLength(100).WithMessage("Parameter name is required.");
            RuleFor(x => x).Must(x => x.NumericValue.HasValue || !string.IsNullOrWhiteSpace(x.TextValue))
                .WithMessage("Either numeric value or text value must be provided.");
        }
    }

    public class BatchEnterLabResultsRequestValidator : AbstractValidator<BatchEnterLabResultsRequest>
    {
        public BatchEnterLabResultsRequestValidator()
        {
            RuleFor(x => x.Parameters).NotEmpty().WithMessage("At least one parameter result must be provided.");
            RuleForEach(x => x.Parameters).SetValidator(new EnterLabParameterResultRequestValidator());
        }
    }

    public class AcknowledgePanicAlertRequestValidator : AbstractValidator<AcknowledgePanicAlertRequest>
    {
        public AcknowledgePanicAlertRequestValidator()
        {
            RuleFor(x => x.AcknowledgeNotes).NotEmpty().MaximumLength(500).WithMessage("Panic acknowledge notes are required.");
        }
    }
}

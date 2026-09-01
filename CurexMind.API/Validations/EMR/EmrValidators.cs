using CurexMind.API.Contracts.EMR;
using FluentValidation;

namespace CurexMind.API.Validations.EMR
{
    public class CreateClinicalProblemRequestValidator : AbstractValidator<CreateClinicalProblemRequest>
    {
        public CreateClinicalProblemRequestValidator()
        {
            RuleFor(x => x.Icd10Code).NotEmpty().MaximumLength(50).WithMessage("ICD-10 code is required.");
            RuleFor(x => x.Description).NotEmpty().MaximumLength(300).WithMessage("Problem description is required.");
            RuleFor(x => x.Status).IsInEnum().WithMessage("Valid problem status is required.");
        }
    }

    public class EvaluateCdssRulesRequestValidator : AbstractValidator<EvaluateCdssRulesRequest>
    {
        public EvaluateCdssRulesRequestValidator()
        {
            RuleFor(x => x.GlasgowComaScaleGcs).InclusiveBetween(3, 15).When(x => x.GlasgowComaScaleGcs.HasValue).WithMessage("GCS score must be between 3 and 15.");
            RuleFor(x => x.CurrentSerumCreatinineMgDl).GreaterThanOrEqualTo(0).When(x => x.CurrentSerumCreatinineMgDl.HasValue).WithMessage("Creatinine must be 0 or greater.");
        }
    }

    public class AcknowledgeCdssAlertRequestValidator : AbstractValidator<AcknowledgeCdssAlertRequest>
    {
        public AcknowledgeCdssAlertRequestValidator()
        {
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Doctor ID is required for alert acknowledgement.");
            RuleFor(x => x.OverrideReason).NotEmpty().MaximumLength(1000).WithMessage("Clinical justification override reason is required.");
        }
    }

    public class CreateChronicCarePlanRequestValidator : AbstractValidator<CreateChronicCarePlanRequest>
    {
        public CreateChronicCarePlanRequestValidator()
        {
            RuleFor(x => x.Condition).IsInEnum().WithMessage("Valid chronic condition is required.");
            RuleFor(x => x.TargetBiometricGoals).NotEmpty().MaximumLength(1000).WithMessage("Target biometric goals are required.");
            RuleFor(x => x.ReviewFrequencyMonths).InclusiveBetween(1, 12).WithMessage("Review frequency must be between 1 and 12 months.");
        }
    }

    public class CreateSbarHandoverRequestValidator : AbstractValidator<CreateSbarHandoverRequest>
    {
        public CreateSbarHandoverRequestValidator()
        {
            RuleFor(x => x.Situation).NotEmpty().MaximumLength(2000).WithMessage("Situation description is required.");
            RuleFor(x => x.Background).NotEmpty().MaximumLength(2000).WithMessage("Background context is required.");
            RuleFor(x => x.Assessment).NotEmpty().MaximumLength(2000).WithMessage("Clinical assessment is required.");
            RuleFor(x => x.Recommendation).NotEmpty().MaximumLength(2000).WithMessage("Clinical recommendation is required.");
        }
    }
}

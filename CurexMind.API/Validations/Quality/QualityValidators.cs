using CurexMind.API.Contracts.Quality;
using FluentValidation;

namespace CurexMind.API.Validations.Quality
{
    public class ReportSafetyIncidentRequestValidator : AbstractValidator<ReportSafetyIncidentRequest>
    {
        public ReportSafetyIncidentRequestValidator()
        {
            RuleFor(x => x.Category).IsInEnum().WithMessage("Valid incident category is required.");
            RuleFor(x => x.Severity).IsInEnum().WithMessage("Valid incident severity is required.");
            RuleFor(x => x.Location).NotEmpty().MaximumLength(200).WithMessage("Incident location is required.");
            RuleFor(x => x.Description).NotEmpty().MaximumLength(4000).WithMessage("Incident description is required.");
            RuleFor(x => x.ImmediateActionTaken).NotEmpty().MaximumLength(2000).WithMessage("Immediate action taken must be documented.");
        }
    }

    public class AddRcaRequestValidator : AbstractValidator<AddRcaRequest>
    {
        public AddRcaRequestValidator()
        {
            RuleFor(x => x.Methodology).NotEmpty().MaximumLength(100).WithMessage("RCA methodology is required.");
            RuleFor(x => x.PrimaryRootCause).NotEmpty().MaximumLength(2000).WithMessage("Primary root cause is required.");
            RuleFor(x => x.ContributingFactors).NotEmpty().MaximumLength(2000).WithMessage("Contributing factors must be documented.");
        }
    }

    public class AddCapaRequestValidator : AbstractValidator<AddCapaRequest>
    {
        public AddCapaRequestValidator()
        {
            RuleFor(x => x.ActionDescription).NotEmpty().MaximumLength(2000).WithMessage("Action description is required.");
            RuleFor(x => x.ResponsiblePersonName).NotEmpty().MaximumLength(200).WithMessage("Responsible person name is required.");
            RuleFor(x => x.TargetCompletionDate).GreaterThan(DateTime.UtcNow.AddDays(-1)).WithMessage("Target completion date must be today or in the future.");
        }
    }

    public class CreateHaiRecordRequestValidator : AbstractValidator<CreateHaiRecordRequest>
    {
        public CreateHaiRecordRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.InfectionType).IsInEnum().WithMessage("Valid HAI infection type is required.");
            RuleFor(x => x.PathogenIdentified).NotEmpty().MaximumLength(200).WithMessage("Pathogen identification is required.");
            RuleFor(x => x.AntibiogramSensitivity).NotEmpty().MaximumLength(1000).WithMessage("Antibiogram sensitivity pattern is required.");
            RuleFor(x => x.DepartmentWard).NotEmpty().MaximumLength(100).WithMessage("Department ward is required.");
        }
    }

    public class RequestAspPreAuthRequestValidator : AbstractValidator<RequestAspPreAuthRequest>
    {
        public RequestAspPreAuthRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.RestrictedDrugName).NotEmpty().MaximumLength(200).WithMessage("Restricted drug name is required.");
            RuleFor(x => x.ClinicalIndication).NotEmpty().MaximumLength(1000).WithMessage("Clinical indication justification is required.");
            RuleFor(x => x.RequestedDurationDays).InclusiveBetween(1, 30).WithMessage("Requested duration must be between 1 and 30 days.");
        }
    }

    public class CreateQualityAuditRequestValidator : AbstractValidator<CreateQualityAuditRequest>
    {
        public CreateQualityAuditRequestValidator()
        {
            RuleFor(x => x.AuditType).IsInEnum().WithMessage("Valid audit type is required.");
            RuleFor(x => x.DepartmentLocation).NotEmpty().MaximumLength(100).WithMessage("Department location is required.");
            RuleFor(x => x.TotalObservationsCount).GreaterThan(0).WithMessage("Total observations count must be greater than 0.");
            RuleFor(x => x.CompliantObservationsCount).GreaterThanOrEqualTo(0).WithMessage("Compliant observations count must be non-negative.");
            RuleFor(x => x.FindingsAndRecommendations).NotEmpty().MaximumLength(3000).WithMessage("Findings and recommendations are required.");
        }
    }
}

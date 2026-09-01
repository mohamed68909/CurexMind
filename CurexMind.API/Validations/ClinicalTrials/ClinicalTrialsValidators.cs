using CurexMind.API.Contracts.ClinicalTrials;
using FluentValidation;

namespace CurexMind.API.Validations.ClinicalTrials
{
    public class CreateProtocolRequestValidator : AbstractValidator<CreateProtocolRequest>
    {
        public CreateProtocolRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(250).WithMessage("Protocol title is required.");
            RuleFor(x => x.Phase).IsInEnum().WithMessage("Valid trial phase is required.");
            RuleFor(x => x.PrincipalInvestigatorDoctorId).NotEmpty().WithMessage("Principal Investigator doctor ID is required.");
            RuleFor(x => x.TargetEnrollment).GreaterThan(0).WithMessage("Target enrollment must be greater than 0.");
        }
    }

    public class AddStudyArmRequestValidator : AbstractValidator<AddStudyArmRequest>
    {
        public AddStudyArmRequestValidator()
        {
            RuleFor(x => x.ArmName).NotEmpty().MaximumLength(100).WithMessage("Arm name is required.");
            RuleFor(x => x.TreatmentIntervention).NotEmpty().MaximumLength(500).WithMessage("Treatment intervention details are required.");
        }
    }

    public class EnrollSubjectRequestValidator : AbstractValidator<EnrollSubjectRequest>
    {
        public EnrollSubjectRequestValidator()
        {
            RuleFor(x => x.TrialProtocolId).NotEmpty().WithMessage("Trial protocol ID is required.");
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.ConsentObtained).Equal(true).WithMessage("Electronic informed consent is mandatory prior to enrollment.");
        }
    }

    public class ReportAdverseEventRequestValidator : AbstractValidator<ReportAdverseEventRequest>
    {
        public ReportAdverseEventRequestValidator()
        {
            RuleFor(x => x.TrialProtocolId).NotEmpty().WithMessage("Trial protocol ID is required.");
            RuleFor(x => x.TrialSubjectId).NotEmpty().WithMessage("Trial subject ID is required.");
            RuleFor(x => x.EventDescription).NotEmpty().MaximumLength(2000).WithMessage("Event description is required.");
            RuleFor(x => x.Severity).IsInEnum().WithMessage("Valid adverse event severity is required.");
            RuleFor(x => x.Causality).IsInEnum().WithMessage("Valid causality assessment is required.");
        }
    }

    public class RegisterBioSpecimenRequestValidator : AbstractValidator<RegisterBioSpecimenRequest>
    {
        public RegisterBioSpecimenRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.SpecimenType).IsInEnum().WithMessage("Valid specimen type is required.");
            RuleFor(x => x.VolumeMl).GreaterThan(0).WithMessage("Volume must be greater than 0.");
            RuleFor(x => x.FreezerIdentifier).NotEmpty().MaximumLength(50).WithMessage("Freezer identifier is required.");
            RuleFor(x => x.RackNumber).NotEmpty().MaximumLength(50).WithMessage("Rack number is required.");
            RuleFor(x => x.BoxNumber).NotEmpty().MaximumLength(50).WithMessage("Box number is required.");
            RuleFor(x => x.GridCoordinate).NotEmpty().MaximumLength(20).WithMessage("Grid coordinate is required.");
        }
    }
}

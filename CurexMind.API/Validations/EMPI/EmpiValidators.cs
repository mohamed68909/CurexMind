using CurexMind.API.Contracts.EMPI;
using FluentValidation;

namespace CurexMind.API.Validations.EMPI
{
    public class MergePatientRequestValidator : AbstractValidator<MergePatientRequest>
    {
        public MergePatientRequestValidator()
        {
            RuleFor(x => x.SourcePatientId).NotEmpty().WithMessage("Source patient ID is required.");
            RuleFor(x => x.TargetPatientId).NotEmpty().WithMessage("Target patient ID is required.");
            RuleFor(x => x).Must(x => x.SourcePatientId != x.TargetPatientId).WithMessage("Source and target patient cannot be identical.");
            RuleFor(x => x.ClinicalReason).NotEmpty().MaximumLength(1000).WithMessage("Clinical reason for merge is required.");
        }
    }

    public class GrantProxyAccessRequestValidator : AbstractValidator<GrantProxyAccessRequest>
    {
        public GrantProxyAccessRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.ProxyUserId).NotEmpty().WithMessage("Proxy user ID is required.");
            RuleFor(x => x.Relationship).IsInEnum().WithMessage("Valid relationship type is required.");
        }
    }

    public class SendPortalMessageRequestValidator : AbstractValidator<SendPortalMessageRequest>
    {
        public SendPortalMessageRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Doctor ID is required.");
            RuleFor(x => x.Subject).NotEmpty().MaximumLength(200).WithMessage("Subject is required.");
            RuleFor(x => x.MessageBody).NotEmpty().MaximumLength(4000).WithMessage("Message body is required.");
        }
    }
}

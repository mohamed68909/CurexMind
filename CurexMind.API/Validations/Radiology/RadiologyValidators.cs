using CurexMind.API.Contracts.Radiology;
using FluentValidation;

namespace CurexMind.API.Validations.Radiology
{
    public class ScheduleRadiologyStudyRequestValidator : AbstractValidator<ScheduleRadiologyStudyRequest>
    {
        public ScheduleRadiologyStudyRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.ModalityType).IsInEnum().WithMessage("Valid modality type is required.");
            RuleFor(x => x.StudyDescription).NotEmpty().MaximumLength(300).WithMessage("Study description is required.");
            RuleFor(x => x.ScheduledAt).NotEmpty().WithMessage("Scheduled date/time is required.");
            RuleFor(x => x.Priority).IsInEnum().WithMessage("Valid study priority is required.");
        }
    }

    public class AcquireStudyRequestValidator : AbstractValidator<AcquireStudyRequest>
    {
        public AcquireStudyRequestValidator()
        {
            RuleFor(x => x.InstanceCount).GreaterThanOrEqualTo(0).WithMessage("Instance image count must be 0 or greater.");
            RuleFor(x => x.SeriesCount).GreaterThanOrEqualTo(0).WithMessage("Series count must be 0 or greater.");
        }
    }

    public class CreateRadiologyReportRequestValidator : AbstractValidator<CreateRadiologyReportRequest>
    {
        public CreateRadiologyReportRequestValidator()
        {
            RuleFor(x => x.ClinicalIndication).NotEmpty().MaximumLength(1000).WithMessage("Clinical indication is required.");
            RuleFor(x => x.Technique).NotEmpty().MaximumLength(1000).WithMessage("Technique narrative is required.");
            RuleFor(x => x.Findings).NotEmpty().MaximumLength(4000).WithMessage("Diagnostic findings narrative is required.");
            RuleFor(x => x.Impression).NotEmpty().MaximumLength(4000).WithMessage("Diagnostic impression is required.");
            RuleFor(x => x.RadsClassificationType).IsInEnum().WithMessage("Valid RADS classification type is required.");
        }
    }

    public class AddRadiologyAddendumRequestValidator : AbstractValidator<AddRadiologyAddendumRequest>
    {
        public AddRadiologyAddendumRequestValidator()
        {
            RuleFor(x => x.AddendumText).NotEmpty().MaximumLength(4000).WithMessage("Addendum text is required.");
        }
    }

    public class AcknowledgeCriticalImagingAlertRequestValidator : AbstractValidator<AcknowledgeCriticalImagingAlertRequest>
    {
        public AcknowledgeCriticalImagingAlertRequestValidator()
        {
            RuleFor(x => x.AcknowledgeNotes).NotEmpty().MaximumLength(500).WithMessage("Acknowledge notes are required.");
        }
    }
}

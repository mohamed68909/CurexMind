using CurexMind.API.Contracts.Inpatient;
using FluentValidation;

namespace CurexMind.API.Validations.Inpatient
{
    public class AdmitPatientRequestValidator : AbstractValidator<AdmitPatientRequest>
    {
        public AdmitPatientRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.BedId).NotEmpty().WithMessage("Bed ID is required.");
            RuleFor(x => x.Department).NotEmpty().MaximumLength(100).WithMessage("Department is required.");
            RuleFor(x => x.AdmissionDiagnosis).NotEmpty().MaximumLength(500).WithMessage("Admission diagnosis is required.");
            RuleFor(x => x.EstimatedStayDays).GreaterThan(0).WithMessage("Estimated stay days must be at least 1.");
        }
    }

    public class CreateInpatientRoundNoteRequestValidator : AbstractValidator<CreateInpatientRoundNoteRequest>
    {
        public CreateInpatientRoundNoteRequestValidator()
        {
            RuleFor(x => x.ShiftName).NotEmpty().MaximumLength(50).WithMessage("Shift name is required.");
            RuleFor(x => x.PainScore).InclusiveBetween(0, 10).WithMessage("Pain score must be between 0 and 10.");
            RuleFor(x => x.ProgressNotes).NotEmpty().MaximumLength(4000).WithMessage("Progress notes are required.");
        }
    }

    public class ScheduleMarItemRequestValidator : AbstractValidator<ScheduleMarItemRequest>
    {
        public ScheduleMarItemRequestValidator()
        {
            RuleFor(x => x.MedicationName).NotEmpty().MaximumLength(200).WithMessage("Medication name is required.");
            RuleFor(x => x.Dosage).NotEmpty().MaximumLength(100).WithMessage("Dosage is required.");
            RuleFor(x => x.Route).IsInEnum().WithMessage("Valid medication route is required.");
            RuleFor(x => x.ScheduledTime).NotEmpty().WithMessage("Scheduled administration time is required.");
        }
    }

    public class TransferBedRequestValidator : AbstractValidator<TransferBedRequest>
    {
        public TransferBedRequestValidator()
        {
            RuleFor(x => x.TargetBedId).NotEmpty().WithMessage("Target Bed ID is required.");
            RuleFor(x => x.TransferReason).NotEmpty().MaximumLength(500).WithMessage("Transfer reason is required.");
        }
    }

    public class DischargePatientRequestValidator : AbstractValidator<DischargePatientRequest>
    {
        public DischargePatientRequestValidator()
        {
            RuleFor(x => x.DischargeType).IsInEnum().WithMessage("Valid discharge type is required.");
            RuleFor(x => x.FinalDiagnosis).NotEmpty().MaximumLength(500).WithMessage("Final diagnosis is required.");
            RuleFor(x => x.HospitalCourse).NotEmpty().MaximumLength(4000).WithMessage("Hospital course summary is required.");
        }
    }
}

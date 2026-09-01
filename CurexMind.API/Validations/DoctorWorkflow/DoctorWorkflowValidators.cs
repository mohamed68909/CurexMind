using CurexMind.API.Contracts.DoctorWorkflow;
using FluentValidation;

namespace CurexMind.API.Validations.DoctorWorkflow
{
    public class CreateDoctorScheduleRequestValidator : AbstractValidator<CreateDoctorScheduleRequest>
    {
        public CreateDoctorScheduleRequestValidator()
        {
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Doctor ID is required.");
            RuleFor(x => x.ClinicId).NotEmpty().WithMessage("Clinic ID is required.");
            RuleFor(x => x.DayOfWeek).IsInEnum().WithMessage("Valid day of week is required.");
            RuleFor(x => x.StartTime).LessThan(x => x.EndTime).WithMessage("Start time must be before end time.");
            RuleFor(x => x.SlotDurationMinutes).InclusiveBetween(5, 120).WithMessage("Slot duration must be between 5 and 120 minutes.");
            RuleFor(x => x.MaxPatientsPerDay).InclusiveBetween(1, 200).WithMessage("Max patients per day must be between 1 and 200.");
        }
    }

    public class CreateDoctorLeaveRequestValidator : AbstractValidator<CreateDoctorLeaveRequest>
    {
        public CreateDoctorLeaveRequestValidator()
        {
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start date is required.");
            RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate).WithMessage("End date must be on or after start date.");
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(300).WithMessage("Reason is required and cannot exceed 300 characters.");
        }
    }

    public class CheckInPatientQueueRequestValidator : AbstractValidator<CheckInPatientQueueRequest>
    {
        public CheckInPatientQueueRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Doctor ID is required.");
            RuleFor(x => x.ClinicId).NotEmpty().WithMessage("Clinic ID is required.");
            RuleFor(x => x.Notes).MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }

    public class CreateClinicalEncounterRequestValidator : AbstractValidator<CreateClinicalEncounterRequest>
    {
        public CreateClinicalEncounterRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Doctor ID is required.");
            RuleFor(x => x.ClinicId).NotEmpty().WithMessage("Clinic ID is required.");
            RuleFor(x => x.ChiefComplaint).NotEmpty().MaximumLength(1000).WithMessage("Chief complaint is required.");
            RuleFor(x => x.HistoryOfPresentIllness).MaximumLength(4000);
            RuleFor(x => x.PhysicalExamination).MaximumLength(4000);
            RuleFor(x => x.DiagnosisNotes).MaximumLength(4000);
            RuleFor(x => x.FollowUpInstructions).MaximumLength(1000);
        }
    }

    public class UpdateClinicalEncounterRequestValidator : AbstractValidator<UpdateClinicalEncounterRequest>
    {
        public UpdateClinicalEncounterRequestValidator()
        {
            RuleFor(x => x.ChiefComplaint).NotEmpty().MaximumLength(1000).WithMessage("Chief complaint is required.");
            RuleFor(x => x.HistoryOfPresentIllness).MaximumLength(4000);
            RuleFor(x => x.PhysicalExamination).MaximumLength(4000);
            RuleFor(x => x.DiagnosisNotes).MaximumLength(4000);
            RuleFor(x => x.FollowUpInstructions).MaximumLength(1000);
        }
    }

    public class CreateEncounterAddendumRequestValidator : AbstractValidator<CreateEncounterAddendumRequest>
    {
        public CreateEncounterAddendumRequestValidator()
        {
            RuleFor(x => x.Note).NotEmpty().MaximumLength(2000).WithMessage("Addendum note is required and cannot exceed 2000 characters.");
        }
    }

    public class CreatePrescriptionRequestValidator : AbstractValidator<CreatePrescriptionRequest>
    {
        public CreatePrescriptionRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Doctor ID is required.");
            RuleFor(x => x.Items).NotEmpty().WithMessage("At least one medication item is required in a prescription.");
            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.MedicationName).NotEmpty().MaximumLength(200).WithMessage("Medication name is required.");
                item.RuleFor(i => i.Strength).NotEmpty().MaximumLength(50).WithMessage("Medication strength is required.");
                item.RuleFor(i => i.Frequency).NotEmpty().MaximumLength(100).WithMessage("Frequency is required.");
                item.RuleFor(i => i.DurationDays).InclusiveBetween(1, 365).WithMessage("Duration must be between 1 and 365 days.");
                item.RuleFor(i => i.Quantity).InclusiveBetween(1, 1000).WithMessage("Quantity must be at least 1.");
            });
        }
    }

    public class CreateDiagnosticOrderRequestValidator : AbstractValidator<CreateDiagnosticOrderRequest>
    {
        public CreateDiagnosticOrderRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Doctor ID is required.");
            RuleFor(x => x.ClinicalIndication).NotEmpty().MaximumLength(1000).WithMessage("Clinical indication is required.");
            RuleFor(x => x.Items).NotEmpty().WithMessage("At least one diagnostic test is required in an order.");
            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.TestCode).NotEmpty().MaximumLength(50).WithMessage("Test code is required.");
                item.RuleFor(i => i.TestName).NotEmpty().MaximumLength(200).WithMessage("Test name is required.");
            });
        }
    }
}

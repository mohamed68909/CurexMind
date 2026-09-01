using CurexMind.API.Contracts.Telemedicine;
using FluentValidation;

namespace CurexMind.API.Validations.Telemedicine
{
    public class CreateTelemedicineSessionRequestValidator : AbstractValidator<CreateTelemedicineSessionRequest>
    {
        public CreateTelemedicineSessionRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Doctor ID is required.");
            RuleFor(x => x.Provider).IsInEnum().WithMessage("Valid virtual room provider is required.");
        }
    }

    public class PatientCheckInRequestValidator : AbstractValidator<PatientCheckInRequest>
    {
        public PatientCheckInRequestValidator()
        {
            RuleFor(x => x.AgreeToInformedConsent).Equal(true).WithMessage("Informed consent agreement is required to enter the waiting room.");
        }
    }

    public class CompleteConsultationRequestValidator : AbstractValidator<CompleteConsultationRequest>
    {
        public CompleteConsultationRequestValidator()
        {
            RuleFor(x => x.DoctorConsultationNotes).NotEmpty().MaximumLength(4000).WithMessage("Doctor consultation notes are required.");
            RuleFor(x => x.ConsultationFeeEGP).GreaterThanOrEqualTo(0).WithMessage("Consultation fee must be non-negative.");
        }
    }

    public class IngestRpmReadingRequestValidator : AbstractValidator<IngestRpmReadingRequest>
    {
        public IngestRpmReadingRequestValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Patient ID is required.");
            RuleFor(x => x.DeviceType).IsInEnum().WithMessage("Valid RPM device type is required.");
            RuleFor(x => x.DeviceSerialNumber).NotEmpty().MaximumLength(100).WithMessage("Device serial number is required.");
            RuleFor(x => x.PrimaryValue).GreaterThan(0).WithMessage("Primary reading value must be positive.");
            RuleFor(x => x.UnitOfMeasure).NotEmpty().MaximumLength(50).WithMessage("Unit of measure is required.");
        }
    }
}

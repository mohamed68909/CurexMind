using CurexMind.API.Contracts.Patient.Requests;
using CurexMind.API.Settings;
using FluentValidation;

namespace CurexMind.API.Validations.Patients
{
    public class CreateEmergencyContactRequestValidator : AbstractValidator<CreateEmergencyContactRequest>
    {
        public CreateEmergencyContactRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150).WithMessage("Full name must not exceed 150 characters.");

            RuleFor(x => x.Relationship)
                .IsInEnum().WithMessage("Valid relationship type is required.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$").WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }

    public class UpdateEmergencyContactRequestValidator : AbstractValidator<UpdateEmergencyContactRequest>
    {
        public UpdateEmergencyContactRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150).WithMessage("Full name must not exceed 150 characters.");

            RuleFor(x => x.Relationship)
                .IsInEnum().WithMessage("Valid relationship type is required.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(\+20|0)?1[0125][0-9]{8}$").WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }

    public class CreatePatientAllergyRequestValidator : AbstractValidator<CreatePatientAllergyRequest>
    {
        public CreatePatientAllergyRequestValidator()
        {
            RuleFor(x => x.Allergen)
                .NotEmpty().WithMessage("Allergen name is required.")
                .MaximumLength(150).WithMessage("Allergen cannot exceed 150 characters.");

            RuleFor(x => x.AllergenType)
                .IsInEnum().WithMessage("Valid allergen type is required.");

            RuleFor(x => x.Severity)
                .IsInEnum().WithMessage("Valid allergy severity is required.");

            RuleFor(x => x.Reaction)
                .NotEmpty().WithMessage("Reaction description is required.")
                .MaximumLength(300).WithMessage("Reaction cannot exceed 300 characters.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }

    public class CreatePatientConditionRequestValidator : AbstractValidator<CreatePatientConditionRequest>
    {
        public CreatePatientConditionRequestValidator()
        {
            RuleFor(x => x.ConditionName)
                .NotEmpty().WithMessage("Condition/disease name is required.")
                .MaximumLength(200).WithMessage("Condition name cannot exceed 200 characters.");

            RuleFor(x => x.ICD10Code)
                .MaximumLength(20).WithMessage("ICD-10 code cannot exceed 20 characters.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Valid condition status is required.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }

    public class UpdatePatientConditionRequestValidator : AbstractValidator<UpdatePatientConditionRequest>
    {
        public UpdatePatientConditionRequestValidator()
        {
            RuleFor(x => x.ConditionName)
                .NotEmpty().WithMessage("Condition/disease name is required.")
                .MaximumLength(200).WithMessage("Condition name cannot exceed 200 characters.");

            RuleFor(x => x.ICD10Code)
                .MaximumLength(20).WithMessage("ICD-10 code cannot exceed 20 characters.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Valid condition status is required.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }

    public class RecordVitalSignsRequestValidator : AbstractValidator<RecordVitalSignsRequest>
    {
        public RecordVitalSignsRequestValidator()
        {
            RuleFor(x => x.SystolicBP)
                .InclusiveBetween(50, 300).WithMessage("Systolic BP must be between 50 and 300 mmHg.");

            RuleFor(x => x.DiastolicBP)
                .InclusiveBetween(30, 200).WithMessage("Diastolic BP must be between 30 and 200 mmHg.");

            RuleFor(x => x.HeartRate)
                .InclusiveBetween(30, 250).WithMessage("Heart rate must be between 30 and 250 bpm.");

            RuleFor(x => x.TemperatureCelsius)
                .InclusiveBetween(30.0m, 45.0m).WithMessage("Temperature must be between 30.0 and 45.0 °C.");

            When(x => x.OxygenSaturation.HasValue, () =>
            {
                RuleFor(x => x.OxygenSaturation!.Value)
                    .InclusiveBetween(50.0m, 100.0m).WithMessage("Oxygen saturation must be between 50% and 100%.");
            });

            When(x => x.HeightCm.HasValue, () =>
            {
                RuleFor(x => x.HeightCm!.Value)
                    .InclusiveBetween(20.0m, 300.0m).WithMessage("Height must be between 20 and 300 cm.");
            });

            When(x => x.WeightKg.HasValue, () =>
            {
                RuleFor(x => x.WeightKg!.Value)
                    .InclusiveBetween(1.0m, 500.0m).WithMessage("Weight must be between 1 and 500 kg.");
            });

            When(x => x.BloodGlucoseMgDl.HasValue, () =>
            {
                RuleFor(x => x.BloodGlucoseMgDl!.Value)
                    .InclusiveBetween(20.0m, 1000.0m).WithMessage("Blood glucose must be between 20 and 1000 mg/dL.");
            });

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }

    public class UploadPatientDocumentRequestValidator : AbstractValidator<UploadPatientDocumentRequest>
    {
        private static readonly string[] AllowedExtensions = [".pdf", ".png", ".jpg", ".jpeg", ".bmp", ".docx", ".doc", ".dicom", ".dcm"];
        private const long MaxFileSizeBytes = 20 * 1024 * 1024; // 20 MB

        public UploadPatientDocumentRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Document title is required.")
                .MaximumLength(200).WithMessage("Document title cannot exceed 200 characters.");

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Valid document category is required.");

            RuleFor(x => x.File)
                .NotNull().WithMessage("A document file is required.")
                .Must(f => f != null && f.Length > 0 && f.Length <= MaxFileSizeBytes)
                .WithMessage("Document file must not exceed 20 MB and cannot be empty.")
                .Must(f =>
                {
                    if (f == null) return false;
                    var ext = Path.GetExtension(f.FileName).ToLowerInvariant();
                    return AllowedExtensions.Contains(ext);
                })
                .WithMessage("Unsupported file format. Allowed formats: PDF, PNG, JPG, JPEG, BMP, DOC, DOCX, DICOM.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }
}

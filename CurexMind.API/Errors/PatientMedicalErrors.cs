using CurexMind.API.Abstractions;
using Microsoft.AspNetCore.Http;

namespace CurexMind.API.Errors
{
    public static class PatientMedicalErrors
    {
        public static readonly Error PatientNotFound = new(
            "Patient.NotFound",
            "The specified patient was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error DuplicateNationalId = new(
            "Patient.DuplicateNationalId",
            "A patient with this National ID already exists in the system.",
            StatusCodes.Status400BadRequest
        );

        public static readonly Error DuplicatePassportNumber = new(
            "Patient.DuplicatePassportNumber",
            "A patient with this Passport Number already exists in the system.",
            StatusCodes.Status400BadRequest
        );

        public static readonly Error InvalidIdentification = new(
            "Patient.InvalidIdentification",
            "Either a valid 14-digit Egyptian National ID or a Passport Number is required.",
            StatusCodes.Status400BadRequest
        );

        public static readonly Error EmergencyContactNotFound = new(
            "EmergencyContact.NotFound",
            "The emergency contact was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error AllergyNotFound = new(
            "Allergy.NotFound",
            "The specified allergy record was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error ConditionNotFound = new(
            "Condition.NotFound",
            "The specified chronic disease/condition record was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error VitalSignsNotFound = new(
            "VitalSigns.NotFound",
            "The specified vital signs record was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error DocumentNotFound = new(
            "Document.NotFound",
            "The requested medical document was not found.",
            StatusCodes.Status404NotFound
        );

        public static readonly Error InvalidDocumentFile = new(
            "Document.InvalidFile",
            "The uploaded document is invalid, exceeds maximum size (20MB), or is an unsupported file type.",
            StatusCodes.Status400BadRequest
        );
    }
}

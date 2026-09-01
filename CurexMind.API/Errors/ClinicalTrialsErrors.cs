using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class ClinicalTrialsErrors
    {
        public static readonly Error ProtocolNotFound =
            new("ClinicalTrials.ProtocolNotFound", "The specified clinical trial protocol was not found.");

        public static readonly Error ArmNotFound =
            new("ClinicalTrials.ArmNotFound", "The specified trial study arm was not found.");

        public static readonly Error SubjectNotFound =
            new("ClinicalTrials.SubjectNotFound", "The specified trial subject enrollment was not found.");

        public static readonly Error PatientAlreadyEnrolled =
            new("ClinicalTrials.PatientAlreadyEnrolled", "This patient is already enrolled in this clinical trial protocol.");

        public static readonly Error ArmRandomizationFailed =
            new("ClinicalTrials.ArmRandomizationFailed", "No study arms are available for subject randomization in this protocol.");

        public static readonly Error SpecimenNotFound =
            new("Biobank.SpecimenNotFound", "The specified biological specimen was not found.");

        public static readonly Error SpecimenAlreadyCheckedOut =
            new("Biobank.SpecimenAlreadyCheckedOut", "The biological specimen is already checked out or consumed.");
    }
}

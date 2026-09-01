using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class MedicalRecordErrors
    {
        public static readonly Error PatientNotFound =
            new("MedicalRecord.PatientNotFound", "The specified patient record was not found.");

        public static readonly Error RiskAlertNotFound =
            new("MedicalRecord.RiskAlertNotFound", "The specified clinical risk alert was not found.");

        public static readonly Error RiskAlertAlreadyResolved =
            new("MedicalRecord.RiskAlertAlreadyResolved", "The clinical risk alert has already been resolved.");

        public static readonly Error InvalidExportFormat =
            new("MedicalRecord.InvalidExportFormat", "The requested export format is not supported.");
    }
}

using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class LaboratoryErrors
    {
        public static readonly Error SpecimenNotFound =
            new("Laboratory.SpecimenNotFound", "The specified laboratory specimen was not found.");

        public static readonly Error SpecimenAlreadyReceived =
            new("Laboratory.SpecimenAlreadyReceived", "Specimen has already been received in the laboratory.");

        public static readonly Error SpecimenAlreadyRejected =
            new("Laboratory.SpecimenAlreadyRejected", "Specimen has already been marked as rejected.");

        public static readonly Error ParameterNotFound =
            new("Laboratory.ParameterNotFound", "The specified laboratory test parameter was not found.");

        public static readonly Error ReportAlreadyVerified =
            new("Laboratory.ReportAlreadyVerified", "The laboratory report has already been verified and signed off.");

        public static readonly Error NoResultsToVerify =
            new("Laboratory.NoResultsToVerify", "No parameter results exist to verify for this specimen.");

        public static readonly Error NoPanicAlertToAcknowledge =
            new("Laboratory.NoPanicAlertToAcknowledge", "There are no unacknowledged critical panic alerts on this specimen.");
    }
}

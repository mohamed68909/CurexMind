using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class InpatientErrors
    {
        public static readonly Error PatientNotFound =
            new("Inpatient.PatientNotFound", "The specified patient was not found.");

        public static readonly Error RoomNotFound =
            new("Inpatient.RoomNotFound", "The specified room was not found.");

        public static readonly Error BedNotFound =
            new("Inpatient.BedNotFound", "The specified bed was not found.");

        public static readonly Error BedNotAvailable =
            new("Inpatient.BedNotAvailable", "The requested bed is not available for admission.");

        public static readonly Error ActiveStayExists =
            new("Inpatient.ActiveStayExists", "Patient already has an active inpatient stay.");

        public static readonly Error StayNotFound =
            new("Inpatient.StayNotFound", "The specified inpatient stay was not found.");

        public static readonly Error StayAlreadyDischarged =
            new("Inpatient.StayAlreadyDischarged", "The inpatient stay has already been discharged.");

        public static readonly Error MarItemNotFound =
            new("Inpatient.MarItemNotFound", "The specified MAR item was not found.");

        public static readonly Error ClearancePending =
            new("Inpatient.ClearancePending", "Patient cannot be discharged until all clearances are completed.");

        public static readonly Error SameBedTransfer =
            new("Inpatient.SameBedTransfer", "Cannot transfer patient to the same bed.");
    }
}

using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class TelemedicineErrors
    {
        public static readonly Error SessionNotFound =
            new("Telemedicine.SessionNotFound", "The specified telemedicine session was not found.");

        public static readonly Error InvalidSessionStatus =
            new("Telemedicine.InvalidSessionStatus", "The telemedicine session is not in a valid status for this action.");

        public static readonly Error ConsentRequired =
            new("Telemedicine.ConsentRequired", "Informed patient consent must be obtained before entering the virtual consultation room.");

        public static readonly Error ReadingNotFound =
            new("Telemedicine.ReadingNotFound", "The specified RPM telemetry reading was not found.");

        public static readonly Error DoctorNotFound =
            new("Telemedicine.DoctorNotFound", "The specified doctor was not found.");

        public static readonly Error PatientNotFound =
            new("Telemedicine.PatientNotFound", "The specified patient was not found.");
    }
}

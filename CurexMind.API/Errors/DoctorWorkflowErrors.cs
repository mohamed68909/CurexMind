using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class DoctorWorkflowErrors
    {
        public static readonly Error ScheduleNotFound =
            new("DoctorSchedule.NotFound", "The requested doctor schedule was not found.");

        public static readonly Error ScheduleConflict =
            new("DoctorSchedule.Conflict", "The specified doctor schedule overlaps with an existing active schedule.");

        public static readonly Error LeaveNotFound =
            new("DoctorLeave.NotFound", "The requested doctor leave record was not found.");

        public static readonly Error LeaveConflict =
            new("DoctorLeave.Conflict", "Doctor already has approved leave during the specified date range.");

        public static readonly Error QueueEntryNotFound =
            new("PatientQueue.NotFound", "The requested patient queue record was not found.");

        public static readonly Error QueueAlreadyCheckedIn =
            new("PatientQueue.AlreadyCheckedIn", "Patient is already checked into the queue for today.");

        public static readonly Error EncounterNotFound =
            new("ClinicalEncounter.NotFound", "The requested clinical encounter was not found.");

        public static readonly Error EncounterAlreadySignedOff =
            new("ClinicalEncounter.AlreadySignedOff", "The clinical encounter has already been signed off and locked.");

        public static readonly Error CannotEditSignedOffEncounter =
            new("ClinicalEncounter.Immutable", "A signed-off encounter cannot be edited directly. Submit an addendum instead.");

        public static readonly Error PrescriptionNotFound =
            new("Prescription.NotFound", "The requested prescription was not found.");

        public static readonly Error DiagnosticOrderNotFound =
            new("DiagnosticOrder.NotFound", "The requested diagnostic test order was not found.");

        public static readonly Error DoctorNotFound =
            new("Doctor.NotFound", "The specified doctor was not found.");

        public static readonly Error PatientNotFound =
            new("Patient.NotFound", "The specified patient was not found.");

        public static readonly Error ClinicNotFound =
            new("Clinic.NotFound", "The specified clinic was not found.");

        public static readonly Error UnauthorizedDoctor =
            new("Doctor.Unauthorized", "You are not authorized to perform actions on behalf of another physician.");
    }
}

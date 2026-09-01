using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class ClinicalEncounter : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public Guid ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        public Guid? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public DateTime EncounterDate { get; set; } = DateTime.UtcNow;
        public EncounterStatus Status { get; set; } = EncounterStatus.Draft;

        // Clinical Core
        public string ChiefComplaint { get; set; } = string.Empty;
        public string? HistoryOfPresentIllness { get; set; }
        public string? PhysicalExamination { get; set; }
        public string? DiagnosisNotes { get; set; }
        public string? PrimaryDiagnosisCode { get; set; }
        public string? PrimaryDiagnosisName { get; set; }

        // Follow up
        public DateTime? FollowUpDate { get; set; }
        public string? FollowUpInstructions { get; set; }

        // Sign-off
        public bool IsSignedOff { get; set; } = false;
        public DateTime? SignedOffAt { get; set; }
        public string? SignedOffByDoctorId { get; set; }
        public ApplicationUser? SignedOffByDoctor { get; set; }

        // Navigation Collections
        public EncounterSoapNote? SoapNote { get; set; }
        public ICollection<EncounterAddendum> Addendums { get; set; } = new List<EncounterAddendum>();
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<DiagnosticOrder> DiagnosticOrders { get; set; } = new List<DiagnosticOrder>();
    }

    public class EncounterSoapNote : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid EncounterId { get; set; }
        public ClinicalEncounter? Encounter { get; set; }

        public string Subjective { get; set; } = string.Empty;
        public string Objective { get; set; } = string.Empty;
        public string Assessment { get; set; } = string.Empty;
        public string Plan { get; set; } = string.Empty;
    }

    public class EncounterAddendum : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid EncounterId { get; set; }
        public ClinicalEncounter? Encounter { get; set; }

        public string DoctorId { get; set; } = string.Empty;
        public ApplicationUser? DoctorUser { get; set; }

        public string Note { get; set; } = string.Empty;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}

using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class TrialAdverseEvent : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid TrialProtocolId { get; set; }
        public ClinicalTrialProtocol? TrialProtocol { get; set; }

        public Guid TrialSubjectId { get; set; }
        public TrialSubjectEnrollment? TrialSubject { get; set; }

        public string ReportedByStaffUserId { get; set; } = string.Empty;
        public ApplicationUser? ReportedByStaffUser { get; set; }

        public string EventDescription { get; set; } = string.Empty;
        public AdverseEventSeverity Severity { get; set; } = AdverseEventSeverity.Mild;
        public AdverseEventCausality Causality { get; set; } = AdverseEventCausality.Possible;

        public bool IsSeriousAdverseEvent { get; set; }
        public bool SaeExpeditedReported { get; set; } // Flagged when expedited 24h regulatory notice sent
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
    }

    public class BioSpecimenSample : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string SpecimenBarcode { get; set; } = string.Empty; // e.g. "BIO-202608-00101"

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid? TrialSubjectId { get; set; }
        public TrialSubjectEnrollment? TrialSubject { get; set; }

        public BioSpecimenType SpecimenType { get; set; } = BioSpecimenType.Serum;
        public decimal VolumeMl { get; set; }

        // Cryo-Storage Coordinates
        public string FreezerIdentifier { get; set; } = string.Empty; // e.g. "CRYO-ULTRA-01"
        public string RackNumber { get; set; } = string.Empty; // e.g. "RACK-03"
        public string BoxNumber { get; set; } = string.Empty; // e.g. "BOX-B"
        public string GridCoordinate { get; set; } = string.Empty; // e.g. "C4"
        public decimal StorageTemperatureCelsius { get; set; } = -80.0m;

        public BioSpecimenStatus Status { get; set; } = BioSpecimenStatus.Stored;
        public DateTime CollectedAt { get; set; } = DateTime.UtcNow;

        // Custody Checkout Log
        public string? CheckedOutByUserId { get; set; }
        public ApplicationUser? CheckedOutByUser { get; set; }
        public DateTime? CheckedOutAt { get; set; }
        public string? CheckoutReason { get; set; }
    }
}

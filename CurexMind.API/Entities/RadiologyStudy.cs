using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class RadiologyStudy : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public string AccessionNumber { get; set; } = string.Empty; // e.g. "RAD-202608-00001"
        public string BarcodeString => AccessionNumber;

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid? DiagnosticOrderId { get; set; }
        public DiagnosticOrder? DiagnosticOrder { get; set; }

        public ModalityType ModalityType { get; set; } = ModalityType.XRay;
        public string StudyDescription { get; set; } = string.Empty; // e.g. "MRI Lumbar Spine with Contrast"

        public Guid? RoomId { get; set; } // Scanner / Modality room
        public Room? Room { get; set; }

        public DateTime ScheduledAt { get; set; } = DateTime.UtcNow;
        public StudyPriority Priority { get; set; } = StudyPriority.Routine;
        public RadiologyStudyStatus Status { get; set; } = RadiologyStudyStatus.Scheduled;

        // DICOM Acquisition Metadata
        public string? StudyInstanceUid { get; set; } // DICOM 1.2.840...
        public int SeriesCount { get; set; }
        public int InstanceCount { get; set; } // Total DICOM image slices
        public double? RadiationDoseDlp { get; set; } // Dose Length Product (mGy*cm) for CT/X-Ray
        public string? DicomViewerUrl { get; set; } // Web viewer URL (e.g. OHIF / Cornerstone)

        public string? PerformedByRadiographerId { get; set; }
        public ApplicationUser? PerformedByRadiographer { get; set; }
        public DateTime? AcquiredAt { get; set; }

        public RadiologyReport? Report { get; set; }
        public RadiologyCriticalAlert? CriticalAlert { get; set; }
    }

    public class RadiologyReport : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid RadiologyStudyId { get; set; }
        public RadiologyStudy? RadiologyStudy { get; set; }

        public string ClinicalIndication { get; set; } = string.Empty;
        public string Technique { get; set; } = string.Empty;
        public string? ComparisonStudy { get; set; }
        public string Findings { get; set; } = string.Empty;
        public string Impression { get; set; } = string.Empty;

        public RadsClassificationType RadsClassificationType { get; set; } = RadsClassificationType.None;
        public string? RadsScore { get; set; } // e.g. "BI-RADS 2 (Benign)", "Lung-RADS 1 (Negative)"

        public bool IsCriticalFinding { get; set; }
        public string? CriticalFindingDescription { get; set; }

        public string? ReportedByRadiologistId { get; set; }
        public ApplicationUser? ReportedByRadiologist { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;

        public ICollection<RadiologyReportAddendum> Addenda { get; set; } = new List<RadiologyReportAddendum>();
    }

    public class RadiologyReportAddendum : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid RadiologyReportId { get; set; }
        public RadiologyReport? RadiologyReport { get; set; }

        public string AddendumText { get; set; } = string.Empty;

        public string? AuthoredByRadiologistId { get; set; }
        public ApplicationUser? AuthoredByRadiologist { get; set; }
        public DateTime AuthoredAt { get; set; } = DateTime.UtcNow;
    }

    public class RadiologyCriticalAlert : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid RadiologyStudyId { get; set; }
        public RadiologyStudy? RadiologyStudy { get; set; }

        public string CriticalFinding { get; set; } = string.Empty;
        public DateTime AlertedAt { get; set; } = DateTime.UtcNow;

        public string? AcknowledgedByDoctorId { get; set; }
        public ApplicationUser? AcknowledgedByDoctor { get; set; }
        public DateTime? AcknowledgedAt { get; set; }
        public string? AcknowledgeNotes { get; set; }
    }
}

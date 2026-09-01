using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class HaiSurveillanceRecord : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public HaiType InfectionType { get; set; }
        public DateTime DiagnosedDate { get; set; } = DateTime.UtcNow;

        public string PathogenIdentified { get; set; } = string.Empty; // e.g. "Methicillin-Resistant Staphylococcus aureus (MRSA)"
        public string AntibiogramSensitivity { get; set; } = string.Empty; // e.g. "Sensitive: Vancomycin, Linezolid | Resistant: Oxacillin, Ceftriaxone"
        public string DepartmentWard { get; set; } = string.Empty; // e.g. "Surgical ICU"

        public int DeviceDaysCount { get; set; } // Central line days, Catheter days, Ventilator days
        public bool IsInfectionControlled { get; set; }

        public string? InfectionControlNurseId { get; set; }
        public ApplicationUser? InfectionControlNurse { get; set; }

        public string? Notes { get; set; }
    }

    public class AspDrugPreAuth : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid? PrescriptionId { get; set; }
        public Prescription? Prescription { get; set; }

        public string RestrictedDrugName { get; set; } = string.Empty; // e.g. "Meropenem 1g IV", "Colistin", "Linezolid"
        public Guid? RequestedByDoctorId { get; set; }
        public Doctor? RequestedByDoctor { get; set; }

        public string ClinicalIndication { get; set; } = string.Empty;
        public string? MicrobiologyCultureResult { get; set; }

        public AspRestrictionStatus Status { get; set; } = AspRestrictionStatus.PendingApproval;

        public string? ReviewedBySpecialistId { get; set; }
        public ApplicationUser? ReviewedBySpecialist { get; set; }
        public DateTime? ReviewedAt { get; set; }

        public string? ReviewNotes { get; set; }
        public int ApprovedDurationDays { get; set; } = 7;
    }

    public class QualityAuditRecord : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public QualityAuditType AuditType { get; set; }
        public DateTime AuditDate { get; set; } = DateTime.UtcNow;
        public string DepartmentLocation { get; set; } = string.Empty; // e.g. "Operating Suites", "Emergency Department"

        public int TotalObservationsCount { get; set; }
        public int CompliantObservationsCount { get; set; }
        public decimal CompliancePercentage { get; set; }

        public string? AuditorStaffUserId { get; set; }
        public ApplicationUser? AuditorStaffUser { get; set; }

        public string FindingsAndRecommendations { get; set; } = string.Empty;
    }
}

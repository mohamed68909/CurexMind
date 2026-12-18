using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class PatientRiskAlert : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public RiskAlertType AlertType { get; set; }
        public RiskAlertSeverity Severity { get; set; }
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public string? RecordedByStaffId { get; set; }
        public ApplicationUser? RecordedByStaff { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ResolvedAt { get; set; }
        public string? ResolvedByStaffId { get; set; }
        public ApplicationUser? ResolvedByStaff { get; set; }
        public string? ResolutionNotes { get; set; }
    }

    public class MedicalRecordAuditLog : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string AccessedByUserId { get; set; } = string.Empty;
        public ApplicationUser? AccessedByUser { get; set; }

        public string Action { get; set; } = string.Empty; // e.g. "ViewedUnifiedEHR", "ExportedMedicalRecord", "BreakGlassAccess"
        public string ResourceName { get; set; } = "UnifiedEHR";
        public string? CorrelationId { get; set; }
        public DateTime AccessedAt { get; set; } = DateTime.UtcNow;
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? AccessReason { get; set; }
    }
}

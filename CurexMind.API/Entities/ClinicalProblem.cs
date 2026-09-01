using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class ClinicalProblem : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string Icd10Code { get; set; } = string.Empty; // e.g. "E11.9", "I10"
        public string Description { get; set; } = string.Empty;

        public ProblemStatus Status { get; set; } = ProblemStatus.Active;
        public DateTime DiagnosedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedDate { get; set; }

        public Guid? DiagnosingDoctorId { get; set; }
        public Doctor? DiagnosingDoctor { get; set; }

        public string? ClinicalNotes { get; set; }
    }

    public class PatientCdssAlert : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public CdssRuleType RuleType { get; set; }
        public CdssAlertSeverity Severity { get; set; }

        public string AlertMessage { get; set; } = string.Empty;
        public string ClinicalRecommendation { get; set; } = string.Empty;

        public DateTime TriggeredAt { get; set; } = DateTime.UtcNow;
        public bool IsAcknowledged { get; set; }

        public Guid? AcknowledgedByDoctorId { get; set; }
        public Doctor? AcknowledgedByDoctor { get; set; }

        public DateTime? AcknowledgedAt { get; set; }
        public string? OverrideReason { get; set; }
    }

    public class ChronicCarePlan : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public ChronicCareCondition Condition { get; set; }

        public Guid? PrimaryDoctorId { get; set; }
        public Doctor? PrimaryDoctor { get; set; }

        public string TargetBiometricGoals { get; set; } = string.Empty; // e.g. "Target HbA1c < 7.0%, BP < 130/80 mmHg, LDL < 70 mg/dL"
        public int ReviewFrequencyMonths { get; set; } = 3;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime NextReviewDate { get; set; } = DateTime.UtcNow.AddMonths(3);

        public bool IsActive { get; set; } = true;
        public string? ActionPlanNotes { get; set; }
    }

    public class ClinicalHandoverSbar : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string? ReportingStaffUserId { get; set; }
        public ApplicationUser? ReportingStaffUser { get; set; }

        public string? ReceivingStaffUserId { get; set; }
        public ApplicationUser? ReceivingStaffUser { get; set; }

        public DateTime HandoverTime { get; set; } = DateTime.UtcNow;

        // Structured SBAR Content
        public string Situation { get; set; } = string.Empty;
        public string Background { get; set; } = string.Empty;
        public string Assessment { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
    }
}

using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class PatientSafetyIncident : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string IncidentNumber { get; set; } = string.Empty; // e.g. "INC-202608-00001"
        public DateTime IncidentDate { get; set; } = DateTime.UtcNow;

        public IncidentCategory Category { get; set; }
        public IncidentSeverity Severity { get; set; }
        public string Location { get; set; } = string.Empty; // e.g. "ICU Bed 4", "OR 3", "General Ward A"

        public Guid? PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string? ReportedByStaffUserId { get; set; }
        public ApplicationUser? ReportedByStaffUser { get; set; }

        public string Description { get; set; } = string.Empty;
        public string ImmediateActionTaken { get; set; } = string.Empty;

        public IncidentStatus Status { get; set; } = IncidentStatus.Reported;
        public bool IsSentinelEvent { get; set; }

        public ICollection<IncidentRootCauseAnalysis> RootCauseAnalyses { get; set; } = new List<IncidentRootCauseAnalysis>();
        public ICollection<CorrectivePreventiveAction> CapaActions { get; set; } = new List<CorrectivePreventiveAction>();
    }

    public class IncidentRootCauseAnalysis : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid IncidentId { get; set; }
        public PatientSafetyIncident? Incident { get; set; }

        public string Methodology { get; set; } = "5-Whys / Fishbone Diagram";
        public string PrimaryRootCause { get; set; } = string.Empty;
        public string ContributingFactors { get; set; } = string.Empty; // Latent system flaws, communication, staffing

        public string? InvestigatedByStaffUserId { get; set; }
        public ApplicationUser? InvestigatedByStaffUser { get; set; }

        public DateTime CompletedDate { get; set; } = DateTime.UtcNow;
    }

    public class CorrectivePreventiveAction : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid IncidentId { get; set; }
        public PatientSafetyIncident? Incident { get; set; }

        public string ActionDescription { get; set; } = string.Empty;
        public DateTime TargetCompletionDate { get; set; }
        public string ResponsiblePersonName { get; set; } = string.Empty;

        public bool IsImplemented { get; set; }
        public DateTime? ImplementedDate { get; set; }
        public string? VerificationNotes { get; set; }
    }
}

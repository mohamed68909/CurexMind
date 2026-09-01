using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class PatientDuplicateMatch : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PrimaryPatientId { get; set; }
        public Patient? PrimaryPatient { get; set; }

        public Guid CandidatePatientId { get; set; }
        public Patient? CandidatePatient { get; set; }

        public decimal MatchScore { get; set; } // e.g. 95.50 (%)
        public string MatchReasons { get; set; } = string.Empty; // e.g. "Exact National ID Match; Name Similarity 94%"

        public DuplicateMatchConfidence Status { get; set; } = DuplicateMatchConfidence.HighProbability;

        public string? ResolvedByStaffUserId { get; set; }
        public ApplicationUser? ResolvedByStaffUser { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }

    public class PatientMergeAudit : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid SourcePatientId { get; set; } // The duplicate patient record that was merged & retired

        public Guid TargetPatientId { get; set; } // The master survivor patient record
        public Patient? TargetPatient { get; set; }

        public string MergedByStaffUserId { get; set; } = string.Empty;
        public ApplicationUser? MergedByStaffUser { get; set; }
        public DateTime MergedAt { get; set; } = DateTime.UtcNow;

        public string MergedEntitiesSummary { get; set; } = string.Empty; // JSON summary of transferred records

        public bool IsUnmerged { get; set; }
        public DateTime? UnmergedAt { get; set; }
    }
}

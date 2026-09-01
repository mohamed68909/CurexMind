using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class PatientCondition : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public string ConditionName { get; set; } = string.Empty;
        public string? ICD10Code { get; set; }
        public ConditionStatus Status { get; set; } = ConditionStatus.Active;
        public DateTime? DiagnosedDate { get; set; }
        public string? Notes { get; set; }
    }
}

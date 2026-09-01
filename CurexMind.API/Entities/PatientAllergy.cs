using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class PatientAllergy : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public string Allergen { get; set; } = string.Empty;
        public AllergenType AllergenType { get; set; } = AllergenType.Drug;
        public AllergySeverity Severity { get; set; } = AllergySeverity.Moderate;
        public string Reaction { get; set; } = string.Empty;
        public DateTime? DiagnosedDate { get; set; }
        public string? Notes { get; set; }
    }
}

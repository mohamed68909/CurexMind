using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class EmergencyContact : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public string FullName { get; set; } = string.Empty;
        public RelationshipType Relationship { get; set; } = RelationshipType.Other;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? AlternativePhoneNumber { get; set; }
        public bool IsPrimary { get; set; } = false;
        public string? Notes { get; set; }
    }
}

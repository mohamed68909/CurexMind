using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class Prescription : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string PrescriptionNumber { get; set; } = string.Empty;

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public Guid? EncounterId { get; set; }
        public ClinicalEncounter? Encounter { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        public bool IsCancelled { get; set; } = false;

        public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
    }

    public class PrescriptionItem : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PrescriptionId { get; set; }
        public Prescription? Prescription { get; set; }

        public string MedicationName { get; set; } = string.Empty;
        public MedicationForm Form { get; set; } = MedicationForm.Tablet;
        public string Strength { get; set; } = string.Empty; // e.g., "500mg"
        public string Frequency { get; set; } = string.Empty; // e.g., "TID (3 times daily)"
        public MedicationRoute Route { get; set; } = MedicationRoute.Oral;
        public int DurationDays { get; set; } = 7;
        public int Quantity { get; set; } = 1;
        public string? Instructions { get; set; } // e.g., "Take after meals"
        public string? AllergyWarning { get; set; }
    }
}

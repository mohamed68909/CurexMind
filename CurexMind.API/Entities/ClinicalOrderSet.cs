using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class ClinicalOrderSet : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public string Title { get; set; } = string.Empty; // e.g., "Acute Tonsillitis / Upper Respiratory Protocol"
        public string Specialty { get; set; } = "General"; // e.g., "Internal Medicine", "Pediatrics", "ENT"
        public string? Description { get; set; }
        public string? DiagnosisIcd10Code { get; set; } // e.g., "J03.90"
        public string? DiagnosisName { get; set; }

        public Guid? CreatedByDoctorId { get; set; }
        public Doctor? CreatedByDoctor { get; set; }

        public bool IsGlobalTemplate { get; set; } = true; // Global for all doctors or custom to a specific doctor
        public bool IsActive { get; set; } = true;

        public ICollection<ClinicalOrderSetItem> Items { get; set; } = new List<ClinicalOrderSetItem>();
    }

    public class ClinicalOrderSetItem : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid OrderSetId { get; set; }
        public ClinicalOrderSet? OrderSet { get; set; }

        public string MedicationName { get; set; } = string.Empty;
        public MedicationForm Form { get; set; } = MedicationForm.Tablet;
        public string Strength { get; set; } = "500mg";
        public string Frequency { get; set; } = "TID (Every 8 hours)";
        public MedicationRoute Route { get; set; } = MedicationRoute.Oral;
        public int DurationDays { get; set; } = 7;
        public int Quantity { get; set; } = 1;
        public string? InstructionsArabic { get; set; } = "قرص كل 8 ساعات بعد الأكل";
        public string? InstructionsEnglish { get; set; } = "1 tablet every 8 hours after meals";
        public string? ClinicalNotes { get; set; }
    }
}

using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class MedicationCatalogItem : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public string TradeName { get; set; } = string.Empty; // e.g. "Augmentin 1g"
        public string GenericName { get; set; } = string.Empty; // e.g. "Amoxicillin / Clavulanic Acid"
        public string? AtcCode { get; set; } // e.g. "J01CR02"
        public DosageForm DosageForm { get; set; } = DosageForm.Tablet;
        public string Strength { get; set; } = string.Empty; // e.g. "1000 mg", "500 mg/5 mL"
        public string Route { get; set; } = "Oral"; // Oral, IV, IM, SC, Topical, Inhalation
        public MedicationScheduleClass ScheduleClass { get; set; } = MedicationScheduleClass.RxOnly;

        public decimal UnitPriceEGP { get; set; }
        public int ReorderThreshold { get; set; } = 20; // Alert if total quantity drops below this
        public bool IsActive { get; set; } = true;

        public ICollection<MedicationInventoryBatch> Batches { get; set; } = new List<MedicationInventoryBatch>();
    }

    public class MedicationInventoryBatch : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid MedicationCatalogItemId { get; set; }
        public MedicationCatalogItem? MedicationCatalogItem { get; set; }

        public Guid? ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        public string BatchNumber { get; set; } = string.Empty; // e.g. "LOT-2026-A109"
        public DateTime ExpiryDate { get; set; }

        public int QuantityReceived { get; set; }
        public int QuantityAvailable { get; set; }
        public decimal UnitCostEGP { get; set; }
    }

    public class PrescriptionDispenseOrder : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PrescriptionId { get; set; }
        public Prescription? Prescription { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string? PharmacistUserId { get; set; }
        public ApplicationUser? PharmacistUser { get; set; }

        public string? WitnessUserId { get; set; }
        public ApplicationUser? WitnessUser { get; set; }

        public DispenseStatus DispenseStatus { get; set; } = DispenseStatus.PendingVerification;
        public decimal TotalCostEGP { get; set; }
        public DateTime? DispensedAt { get; set; }
        public string? DispenseNotes { get; set; }

        public ICollection<PrescriptionDispenseItem> Items { get; set; } = new List<PrescriptionDispenseItem>();
    }

    public class PrescriptionDispenseItem : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PrescriptionDispenseOrderId { get; set; }
        public PrescriptionDispenseOrder? PrescriptionDispenseOrder { get; set; }

        public Guid? PrescriptionItemId { get; set; }
        public PrescriptionItem? PrescriptionItem { get; set; }

        public Guid MedicationCatalogItemId { get; set; }
        public MedicationCatalogItem? MedicationCatalogItem { get; set; }

        public Guid? BatchId { get; set; }
        public MedicationInventoryBatch? Batch { get; set; }

        public int QuantityDispensed { get; set; }
        public decimal UnitPriceEGP { get; set; }

        public string? InstructionsArabic { get; set; } // e.g. "قرص مرتين يومياً بعد الأكل"
        public string? InstructionsEnglish { get; set; } // e.g. "Take 1 tablet twice daily after meals"
    }

    public class ControlledSubstanceLog : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PrescriptionId { get; set; }
        public Prescription? Prescription { get; set; }

        public Guid MedicationCatalogItemId { get; set; }
        public MedicationCatalogItem? MedicationCatalogItem { get; set; }

        public int QuantityDispensed { get; set; }

        public Guid? OrderingDoctorId { get; set; }
        public Doctor? OrderingDoctor { get; set; }

        public string? DispensingPharmacistId { get; set; }
        public ApplicationUser? DispensingPharmacist { get; set; }

        public string? WitnessStaffId { get; set; }
        public ApplicationUser? WitnessStaff { get; set; }

        public Guid? PatientId { get; set; }
        public Patient? Patient { get; set; }

        public DateTime DispensedAt { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
    }
}

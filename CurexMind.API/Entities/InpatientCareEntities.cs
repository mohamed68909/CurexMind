using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class InpatientRoundNote : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid StayId { get; set; }
        public Stay? Stay { get; set; }

        public string ShiftName { get; set; } = "Morning"; // Morning, Evening, Night
        public int PainScore { get; set; } // 1-10
        public string? DietStatus { get; set; } // NPO, Regular, Diabetic, Liquid
        public string? MobilityStatus { get; set; } // Bedrest, Assist, Independent
        public string? IvLinesCatheters { get; set; } // Peripheral IV right arm, Foley catheter
        public string ProgressNotes { get; set; } = string.Empty;

        public string? NurseStaffId { get; set; }
        public ApplicationUser? NurseStaff { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    }

    public class InpatientMarItem : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid StayId { get; set; }
        public Stay? Stay { get; set; }

        public Guid? PrescriptionItemId { get; set; }
        public PrescriptionItem? PrescriptionItem { get; set; }

        public string MedicationName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public MedicationRoute Route { get; set; } = MedicationRoute.Oral;

        public DateTime ScheduledTime { get; set; }
        public DateTime? AdministeredTime { get; set; }

        public string? AdministeredByNurseId { get; set; }
        public ApplicationUser? AdministeredByNurse { get; set; }

        public MarStatus Status { get; set; } = MarStatus.Scheduled;
        public string? Notes { get; set; }
    }

    public class BedTransferLog : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid StayId { get; set; }
        public Stay? Stay { get; set; }

        public Guid FromBedId { get; set; }
        public Bed? FromBed { get; set; }

        public Guid ToBedId { get; set; }
        public Bed? ToBed { get; set; }

        public DateTime TransferDate { get; set; } = DateTime.UtcNow;
        public string TransferReason { get; set; } = string.Empty;

        public string? TransferredByStaffId { get; set; }
        public ApplicationUser? TransferredByStaff { get; set; }
    }

    public class DischargeSummary : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid StayId { get; set; }
        public Stay? Stay { get; set; }

        public DateTime DischargeDate { get; set; } = DateTime.UtcNow;
        public DischargeType DischargeType { get; set; } = DischargeType.Routine;

        public string FinalDiagnosis { get; set; } = string.Empty;
        public string? PrimaryIcd10Code { get; set; }
        public string HospitalCourse { get; set; } = string.Empty;
        public string? DischargeMedications { get; set; }
        public string? FollowUpInstructions { get; set; }

        // Multidisciplinary Clearance
        public DischargeClearanceStatus MedicalClearance { get; set; } = DischargeClearanceStatus.Pending;
        public DischargeClearanceStatus FinancialClearance { get; set; } = DischargeClearanceStatus.Pending;
        public DischargeClearanceStatus NursingClearance { get; set; } = DischargeClearanceStatus.Pending;

        public string? DischargedByDoctorId { get; set; }
        public ApplicationUser? DischargedByDoctor { get; set; }
    }
}

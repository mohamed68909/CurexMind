using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class SurgeryBooking : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid RoomId { get; set; } // OR Theater Room
        public Room? Room { get; set; }

        public Guid LeadSurgeonId { get; set; }
        public Doctor? LeadSurgeon { get; set; }

        public Guid? AnesthesiologistId { get; set; }
        public Doctor? Anesthesiologist { get; set; }

        public DateTime ScheduledStartTime { get; set; }
        public DateTime ScheduledEndTime { get; set; }

        public string ProcedureName { get; set; } = string.Empty;
        public SurgeryType SurgeryType { get; set; } = SurgeryType.Elective;
        public SurgeryStatus Status { get; set; } = SurgeryStatus.Scheduled;

        public string? Notes { get; set; }

        // Associated workflow records
        public PreOpEvaluation? PreOpEvaluation { get; set; }
        public SurgicalSafetyChecklist? SafetyChecklist { get; set; }
        public IntraOpLog? IntraOpLog { get; set; }
        public PacuRecord? PacuRecord { get; set; }
        public OperativeReport? OperativeReport { get; set; }
        public ICollection<SurgicalConsumableItem> Consumables { get; set; } = new List<SurgicalConsumableItem>();
    }

    public class PreOpEvaluation : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SurgeryBookingId { get; set; }
        public SurgeryBooking? SurgeryBooking { get; set; }

        public AsaScore AsaScore { get; set; } = AsaScore.ASA_I;
        public MallampatiScore MallampatiScore { get; set; } = MallampatiScore.Class_I;
        public int NpoStatusHours { get; set; } // Fasting hours
        public string? AirwayNotes { get; set; }
        public AnesthesiaType AnesthesiaPlan { get; set; } = AnesthesiaType.General;
        public string? CardiacPulmonaryRisk { get; set; }

        public bool IsClearedForSurgery { get; set; } = true;
        public string? PreOpNotes { get; set; }

        public string? EvaluatedByDoctorId { get; set; }
        public ApplicationUser? EvaluatedByDoctor { get; set; }
        public DateTime EvaluatedAt { get; set; } = DateTime.UtcNow;
    }

    public class SurgicalSafetyChecklist : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SurgeryBookingId { get; set; }
        public SurgeryBooking? SurgeryBooking { get; set; }

        // Phase 1: Sign-In (Before induction of anesthesia)
        public bool SignInCompleted { get; set; }
        public DateTime? SignInCompletedAt { get; set; }
        public string? SignInNurseId { get; set; }
        public ApplicationUser? SignInNurse { get; set; }
        public string? SignInNotes { get; set; }

        // Phase 2: Time-Out (Before skin incision)
        public bool TimeOutCompleted { get; set; }
        public DateTime? TimeOutCompletedAt { get; set; }
        public string? TimeOutNurseId { get; set; }
        public ApplicationUser? TimeOutNurse { get; set; }
        public bool AntibioticProphylaxisGiven { get; set; }
        public string? TimeOutNotes { get; set; }

        // Phase 3: Sign-Out (Before patient leaves OR)
        public bool SignOutCompleted { get; set; }
        public DateTime? SignOutCompletedAt { get; set; }
        public string? SignOutNurseId { get; set; }
        public ApplicationUser? SignOutNurse { get; set; }
        public bool SpongesNeedleCountsCorrect { get; set; }
        public bool SpecimensLabeled { get; set; }
        public string? SignOutNotes { get; set; }
    }

    public class IntraOpLog : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SurgeryBookingId { get; set; }
        public SurgeryBooking? SurgeryBooking { get; set; }

        public DateTime IncisionTime { get; set; }
        public DateTime ClosureTime { get; set; }

        public int EstimatedBloodLossMl { get; set; }
        public int UrineOutputMl { get; set; }
        public int FluidsAdministeredMl { get; set; }

        public string SurgicalFindings { get; set; } = string.Empty;
        public string? Complications { get; set; }

        public string? ScrubNurseId { get; set; }
        public ApplicationUser? ScrubNurse { get; set; }

        public string? CirculatingNurseId { get; set; }
        public ApplicationUser? CirculatingNurse { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    }

    public class PacuRecord : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SurgeryBookingId { get; set; }
        public SurgeryBooking? SurgeryBooking { get; set; }

        public DateTime AdmissionTime { get; set; } = DateTime.UtcNow;
        public DateTime? DischargeTime { get; set; }

        // Aldrete Recovery Criteria (0 - 2 each)
        public int ActivityScore { get; set; } // 0=unable, 1=2 extremities, 2=4 extremities
        public int RespirationScore { get; set; } // 0=apneic, 1=dyspnea/shallow, 2=deep breath/cough
        public int CirculationScore { get; set; } // 0=BP +/-50%, 1=BP +/-20-50%, 2=BP +/-20% of preop
        public int ConsciousnessScore { get; set; } // 0=unresponsive, 1=arousable on calling, 2=fully awake
        public int O2SaturationScore { get; set; } // 0=SpO2<90% with O2, 1=needs O2 for SpO2>90%, 2=SpO2>92% on room air

        public int TotalAldreteScore => ActivityScore + RespirationScore + CirculationScore + ConsciousnessScore + O2SaturationScore;
        public bool IsDischargeCriteriaMet => TotalAldreteScore >= 9;

        public PacuDestination DischargeDestination { get; set; } = PacuDestination.Ward;
        public string? NurseNotes { get; set; }

        public string? PacuNurseId { get; set; }
        public ApplicationUser? PacuNurse { get; set; }
    }

    public class OperativeReport : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SurgeryBookingId { get; set; }
        public SurgeryBooking? SurgeryBooking { get; set; }

        public string PreOpDiagnosis { get; set; } = string.Empty;
        public string PostOpDiagnosis { get; set; } = string.Empty;
        public string ProcedureDescription { get; set; } = string.Empty;

        // Post-Operative Orders
        public string? DvtProphylaxisOrders { get; set; }
        public string? PostOpAnalgesiaOrders { get; set; }
        public string? WoundCareOrders { get; set; }
        public string? DietOrders { get; set; }
        public string? ActivityOrders { get; set; }

        public string? ReportedByDoctorId { get; set; }
        public ApplicationUser? ReportedByDoctor { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
    }

    public class SurgicalConsumableItem : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SurgeryBookingId { get; set; }
        public SurgeryBooking? SurgeryBooking { get; set; }

        public string ItemName { get; set; } = string.Empty;
        public SurgicalConsumableCategory Category { get; set; } = SurgicalConsumableCategory.Implant;
        public string? LotSerialNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int QuantityUsed { get; set; } = 1;
        public decimal UnitCostEGP { get; set; }
        public bool SterilityVerified { get; set; } = true;
        public string? Notes { get; set; }
    }
}

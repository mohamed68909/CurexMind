using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class EmergencyVisit : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public string EmergencyAccessionNumber { get; set; } = string.Empty; // e.g. "EMG-202608-00001"
        public string BarcodeString => EmergencyAccessionNumber;

        public Guid? PatientId { get; set; }
        public Patient? Patient { get; set; }

        public bool IsUnidentifiedPatient { get; set; }
        public string? TraumaAlias { get; set; } // e.g. "TRAUMA-UNKNOWN-MALE-01"

        public DateTime ArrivalTime { get; set; } = DateTime.UtcNow;
        public string ChiefComplaint { get; set; } = string.Empty;
        public string ArrivalMode { get; set; } = "Walk-In"; // Ambulance, Walk-In, Helicopter, Police

        public Guid? AssignedDoctorId { get; set; }
        public Doctor? AssignedDoctor { get; set; }

        public string? AssignedNurseUserId { get; set; }
        public ApplicationUser? AssignedNurseUser { get; set; }

        public string? AssignedBayName { get; set; } // e.g. "Resus-1", "Trauma-2", "Acute-4", "FastTrack-1"
        public EmergencyBayType BayType { get; set; } = EmergencyBayType.TriageArea;

        public EmergencyVisitStatus Status { get; set; } = EmergencyVisitStatus.Arrived;
        public EsiTriageLevel? CurrentEsiLevel { get; set; }

        // Disposition
        public EmergencyDispositionType? DispositionType { get; set; }
        public DateTime? DispositionTime { get; set; }
        public string? DispositionNotes { get; set; }

        public ICollection<EmergencyTriageAssessment> TriageAssessments { get; set; } = new List<EmergencyTriageAssessment>();
        public ICollection<EmergencyStatOrder> StatOrders { get; set; } = new List<EmergencyStatOrder>();
        public ICollection<EmergencyCodeActivation> CodeActivations { get; set; } = new List<EmergencyCodeActivation>();
    }

    public class EmergencyTriageAssessment : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid EmergencyVisitId { get; set; }
        public EmergencyVisit? EmergencyVisit { get; set; }

        public string? TriageNurseUserId { get; set; }
        public ApplicationUser? TriageNurseUser { get; set; }

        public DateTime AssessedAt { get; set; } = DateTime.UtcNow;
        public EsiTriageLevel EsiLevel { get; set; } = EsiTriageLevel.Level3_Urgent;

        // Vital Signs & Acuity Assessment
        public double? TemperatureCelsius { get; set; }
        public int? HeartRateBpm { get; set; }
        public int? BloodPressureSystolic { get; set; }
        public int? BloodPressureDiastolic { get; set; }
        public int? RespiratoryRate { get; set; }
        public double? OxygenSaturationSpo2 { get; set; }
        public int? GlasgowComaScaleGcs { get; set; } // 3 to 15
        public int? PainScore0to10 { get; set; }

        public bool HasHighRiskRedFlags { get; set; }
        public string? TriageNotes { get; set; }
    }

    public class EmergencyStatOrder : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid EmergencyVisitId { get; set; }
        public EmergencyVisit? EmergencyVisit { get; set; }

        public Guid? DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public EmergencyStatOrderType OrderType { get; set; } = EmergencyStatOrderType.Medication;
        public string Description { get; set; } = string.Empty; // e.g. "Stat IV Morphine 5mg", "Stat Troponin-I + ECG"
        public DateTime OrderedAt { get; set; } = DateTime.UtcNow;
        public bool IsStat { get; set; } = true;

        public bool IsExecuted { get; set; }
        public string? ExecutedByNurseUserId { get; set; }
        public ApplicationUser? ExecutedByNurseUser { get; set; }
        public DateTime? ExecutedAt { get; set; }
        public string? ExecutionNotes { get; set; }
    }

    public class EmergencyCodeActivation : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid EmergencyVisitId { get; set; }
        public EmergencyVisit? EmergencyVisit { get; set; }

        public EmergencyCodeType CodeType { get; set; } = EmergencyCodeType.CodeBlue_CardiacArrest;
        public DateTime ActivatedAt { get; set; } = DateTime.UtcNow;

        public string? ActivatedByUserId { get; set; }
        public ApplicationUser? ActivatedByUser { get; set; }

        public Guid? ResuscitationLeaderDoctorId { get; set; }
        public Doctor? ResuscitationLeaderDoctor { get; set; }

        public int CprCyclesCount { get; set; }
        public int DefibrillationShocksCount { get; set; }
        public int EpinephrineDosesCount { get; set; }

        public bool AchievedRosc { get; set; } // Return of Spontaneous Circulation
        public DateTime? RoscTime { get; set; }
        public string? OutcomeNotes { get; set; }
    }
}

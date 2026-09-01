using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class Stay : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = default!;

        public Guid? BedId { get; set; }
        public Bed? Bed { get; set; }

        public Guid? AdmittingDoctorId { get; set; }
        public Doctor? AdmittingDoctor { get; set; }

        public string Department { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string BedNumber { get; set; } = string.Empty;

        public StayType StayType { get; set; } = StayType.Inpatient;
        public StayStatus Status { get; set; } = StayStatus.Active;

        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }

        public int EstimatedStayDays { get; set; } = 3;
        public string? AdmissionDiagnosis { get; set; }
        public string? Notes { get; set; }

        public string RoomBed => $"{RoomNumber}-{BedNumber}";

        // Inpatient care navigations
        public DischargeSummary? DischargeSummary { get; set; }
        public ICollection<InpatientRoundNote> RoundNotes { get; set; } = new List<InpatientRoundNote>();
        public ICollection<InpatientMarItem> MarItems { get; set; } = new List<InpatientMarItem>();
        public ICollection<BedTransferLog> TransferLogs { get; set; } = new List<BedTransferLog>();
    }
}

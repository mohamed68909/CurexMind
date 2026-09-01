using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class QueueToken : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string TokenNumber { get; set; } = string.Empty;
        public int SequentialNumber { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public Guid ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        public Guid? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public Guid? QueueEntryId { get; set; }
        public PatientQueueEntry? QueueEntry { get; set; }

        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
        public int EstimatedWaitMinutes { get; set; }
        public string? Barcode { get; set; }
        public string? PrintableSlipText { get; set; }
    }

    public class CashDrawerShift : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? ReceptionistUserId { get; set; }
        public ApplicationUser? ReceptionistUser { get; set; }

        public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedAt { get; set; }

        public decimal OpeningBalance { get; set; }
        public decimal TotalCashCollected { get; set; }
        public decimal TotalCardCollected { get; set; }
        public decimal TotalRefunds { get; set; }

        public decimal ExpectedClosingCash => OpeningBalance + TotalCashCollected - TotalRefunds;
        public decimal? ActualClosingCash { get; set; }
        public decimal? VarianceAmount => ActualClosingCash.HasValue ? ActualClosingCash.Value - ExpectedClosingCash : null;

        public ShiftStatus Status { get; set; } = ShiftStatus.Open;
        public string? Notes { get; set; }
    }
}

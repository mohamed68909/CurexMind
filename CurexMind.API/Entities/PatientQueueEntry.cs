using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class PatientQueueEntry : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public Guid ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        public Guid? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public int QueueNumber { get; set; }
        public QueueStatus Status { get; set; } = QueueStatus.Waiting;

        public DateTime QueueDate { get; set; } = DateTime.UtcNow.Date;
        public DateTime CheckInTime { get; set; } = DateTime.UtcNow;
        public DateTime? CalledTime { get; set; }
        public DateTime? ConsultationStartTime { get; set; }
        public DateTime? ConsultationEndTime { get; set; }

        public string? Notes { get; set; }
    }
}

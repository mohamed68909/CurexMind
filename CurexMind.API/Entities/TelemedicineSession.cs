using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class TelemedicineSession : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string SessionCode { get; set; } = string.Empty; // e.g. "TELE-202608-00001"

        public Guid? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public DateTime ScheduledStartTime { get; set; }
        public DateTime? ActualStartTime { get; set; }
        public DateTime? ActualEndTime { get; set; }
        public int DurationMinutes { get; set; }

        public TelemedicineSessionStatus Status { get; set; } = TelemedicineSessionStatus.Scheduled;
        public VirtualRoomProvider Provider { get; set; } = VirtualRoomProvider.InternalWebRtc;
        public string RoomUrl { get; set; } = string.Empty;
        public string MeetingToken { get; set; } = string.Empty;

        public bool InformedConsentObtained { get; set; }
        public DateTime? ConsentTimestamp { get; set; }

        public string? DoctorConsultationNotes { get; set; }
        public Guid? PrescriptionId { get; set; }
        public Prescription? Prescription { get; set; }

        public bool IsBilled { get; set; }
    }

    public class RpmTelemetryReading : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public RpmDeviceType DeviceType { get; set; }
        public string DeviceSerialNumber { get; set; } = string.Empty;
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        public decimal PrimaryValue { get; set; } // e.g. Systolic BP (140) or Blood Glucose (110) or SpO2 (98) or Weight (82.5)
        public decimal? SecondaryValue { get; set; } // e.g. Diastolic BP (90) or Pulse Rate (72)
        public string UnitOfMeasure { get; set; } = string.Empty; // e.g. "mmHg", "mg/dL", "%", "kg"

        public RpmAlertSeverity AlertSeverity { get; set; } = RpmAlertSeverity.Normal;
        public string? AlertMessage { get; set; }

        public bool IsAcknowledgedByClinician { get; set; }
        public string? AcknowledgedByStaffUserId { get; set; }
        public ApplicationUser? AcknowledgedByStaffUser { get; set; }
        public DateTime? AcknowledgedAt { get; set; }
    }
}

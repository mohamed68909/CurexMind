using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class DoctorSchedule : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public Guid ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public int SlotDurationMinutes { get; set; } = 15;
        public int MaxPatientsPerDay { get; set; } = 30;
        public bool IsActive { get; set; } = true;
        public string? Notes { get; set; }
    }

    public class DoctorLeave : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = true;
    }
}

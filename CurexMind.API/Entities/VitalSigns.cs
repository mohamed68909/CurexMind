using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class VitalSigns : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public string? RecordedByStaffId { get; set; }
        public ApplicationUser? RecordedByStaff { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        // Vitals metrics
        public int SystolicBP { get; set; }
        public int DiastolicBP { get; set; }
        public int HeartRate { get; set; }
        public int? RespiratoryRate { get; set; }
        public decimal TemperatureCelsius { get; set; }
        public decimal? OxygenSaturation { get; set; }
        public decimal? HeightCm { get; set; }
        public decimal? WeightKg { get; set; }
        public decimal? BloodGlucoseMgDl { get; set; }

        public string? Notes { get; set; }

        // Computed BMI
        public decimal? Bmi
        {
            get
            {
                if (HeightCm.HasValue && WeightKg.HasValue && HeightCm.Value > 0)
                {
                    var heightM = HeightCm.Value / 100m;
                    return Math.Round(WeightKg.Value / (heightM * heightM), 2);
                }
                return null;
            }
        }
    }
}

namespace CurexMind.API.Contracts.Patient.Requests
{
    public record RecordVitalSignsRequest(
        Guid? AppointmentId,
        int SystolicBP,
        int DiastolicBP,
        int HeartRate,
        int? RespiratoryRate = null,
        decimal TemperatureCelsius = 37.0m,
        decimal? OxygenSaturation = null,
        decimal? HeightCm = null,
        decimal? WeightKg = null,
        decimal? BloodGlucoseMgDl = null,
        string? Notes = null
    );

    public record VitalSignsResponse(
        Guid Id,
        Guid PatientId,
        Guid? AppointmentId,
        string? RecordedByStaffId,
        string? RecordedByStaffName,
        DateTime RecordedAt,
        int SystolicBP,
        int DiastolicBP,
        int HeartRate,
        int? RespiratoryRate,
        decimal TemperatureCelsius,
        decimal? OxygenSaturation,
        decimal? HeightCm,
        decimal? WeightKg,
        decimal? Bmi,
        decimal? BloodGlucoseMgDl,
        string? Notes
    );
}

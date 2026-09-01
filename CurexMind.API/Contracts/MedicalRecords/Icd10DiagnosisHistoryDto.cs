namespace CurexMind.API.Contracts.MedicalRecords
{
    public record Icd10DiagnosisHistoryItem(
        Guid EncounterId,
        DateTime DiagnosisDate,
        string DiagnosisCode,
        string DiagnosisName,
        string? DiagnosisNotes,
        string DoctorName,
        string ClinicName,
        bool IsChronicCondition
    );

    public record VitalSignsAnalyticsResponse(
        Guid PatientId,
        int TotalReadings,
        DateTime? FirstRecordedDate,
        DateTime? LastRecordedDate,

        // Blood Pressure (mmHg)
        int? MinSystolicBp,
        int? MaxSystolicBp,
        double? AvgSystolicBp,
        int? MinDiastolicBp,
        int? MaxDiastolicBp,
        double? AvgDiastolicBp,

        // Heart Rate (bpm)
        int? MinHeartRate,
        int? MaxHeartRate,
        double? AvgHeartRate,

        // Temperature (C)
        decimal? MinTemperature,
        decimal? MaxTemperature,
        decimal? AvgTemperature,

        // Oxygen Saturation (%)
        decimal? MinOxygenSaturation,
        decimal? MaxOxygenSaturation,
        decimal? AvgOxygenSaturation,

        // BMI
        decimal? LatestBmi,

        // Clinical Alert Indicators
        bool HasHypertensiveReadings,
        bool HasFeverSpikes,
        bool HasTachycardia,
        bool HasHypoxemia,

        // Time Series
        IReadOnlyList<VitalSignTimeSeriesPoint> TimeSeries
    );

    public record VitalSignTimeSeriesPoint(
        Guid Id,
        DateTime RecordedAt,
        int? SystolicBp,
        int? DiastolicBp,
        int? HeartRate,
        decimal? Temperature,
        int? RespiratoryRate,
        decimal? OxygenSaturation,
        decimal? Bmi
    );
}

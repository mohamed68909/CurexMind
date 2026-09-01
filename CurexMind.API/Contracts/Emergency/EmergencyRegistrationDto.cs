using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Emergency
{
    public record RegisterEmergencyVisitRequest(
        Guid? PatientId,
        bool IsUnidentifiedPatient,
        string? TraumaAlias, // e.g. "TRAUMA-UNKNOWN-MALE-01"
        string ChiefComplaint,
        string ArrivalMode,
        string? AssignedBayName,
        EmergencyBayType BayType = EmergencyBayType.TriageArea
    );

    public record EmergencyVisitResponse(
        Guid Id,
        string EmergencyAccessionNumber,
        string BarcodeString,
        Guid? PatientId,
        string PatientName,
        string MedicalRecordNumber,
        bool IsUnidentifiedPatient,
        string? TraumaAlias,
        DateTime ArrivalTime,
        string ChiefComplaint,
        string ArrivalMode,
        Guid? AssignedDoctorId,
        string? AssignedDoctorName,
        string? AssignedNurseName,
        string? AssignedBayName,
        EmergencyBayType BayType,
        EmergencyVisitStatus Status,
        EsiTriageLevel? CurrentEsiLevel,
        EmergencyDispositionType? DispositionType,
        DateTime? DispositionTime,
        string? DispositionNotes,
        int ElapsedMinutesInED
    );

    public record RecordTriageAssessmentRequest(
        EsiTriageLevel EsiLevel,
        double? TemperatureCelsius,
        int? HeartRateBpm,
        int? BloodPressureSystolic,
        int? BloodPressureDiastolic,
        int? RespiratoryRate,
        double? OxygenSaturationSpo2,
        int? GlasgowComaScaleGcs,
        int? PainScore0to10,
        string? TriageNotes
    );

    public record EmergencyTriageAssessmentResponse(
        Guid Id,
        Guid EmergencyVisitId,
        string? TriageNurseName,
        DateTime AssessedAt,
        EsiTriageLevel EsiLevel,
        double? TemperatureCelsius,
        int? HeartRateBpm,
        int? BloodPressureSystolic,
        int? BloodPressureDiastolic,
        int? RespiratoryRate,
        double? OxygenSaturationSpo2,
        int? GlasgowComaScaleGcs,
        int? PainScore0to10,
        bool HasHighRiskRedFlags,
        string? TriageNotes
    );
}

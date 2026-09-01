using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.EMR
{
    public record TimelineEventItemResponse(
        Guid EventId,
        TimelineEventType EventType,
        DateTime EventDate,
        string Title,
        string Summary,
        string? PerformedByName,
        string? ClinicalDetails
    );

    public record LongitudinalPatientTimelineResponse(
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        string Gender,
        int Age,
        IReadOnlyList<TimelineEventItemResponse> TimelineEvents
    );

    public record EvaluateCdssRulesRequest(
        double? TemperatureCelsius,
        int? HeartRateBpm,
        int? RespiratoryRate,
        int? BloodPressureSystolic,
        int? BloodPressureDiastolic,
        double? OxygenSaturationSpo2,
        int? GlasgowComaScaleGcs,
        decimal? CurrentSerumCreatinineMgDl,
        decimal? BaselineSerumCreatinineMgDl,
        IReadOnlyList<string>? PrescribedMedicationActiveIngredients
    );

    public record PatientCdssAlertResponse(
        Guid Id,
        Guid PatientId,
        CdssRuleType RuleType,
        CdssAlertSeverity Severity,
        string AlertMessage,
        string ClinicalRecommendation,
        DateTime TriggeredAt,
        bool IsAcknowledged,
        string? AcknowledgedByDoctorName,
        DateTime? AcknowledgedAt,
        string? OverrideReason
    );

    public record AcknowledgeCdssAlertRequest(
        Guid DoctorId,
        string OverrideReason
    );
}

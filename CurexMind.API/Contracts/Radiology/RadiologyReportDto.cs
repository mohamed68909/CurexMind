using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Radiology
{
    public record CreateRadiologyReportRequest(
        string ClinicalIndication,
        string Technique,
        string? ComparisonStudy,
        string Findings,
        string Impression,
        RadsClassificationType RadsClassificationType = RadsClassificationType.None,
        string? RadsScore = null,
        bool IsCriticalFinding = false,
        string? CriticalFindingDescription = null
    );

    public record AddRadiologyAddendumRequest(
        string AddendumText
    );

    public record RadiologyReportAddendumResponse(
        Guid Id,
        Guid RadiologyReportId,
        string AddendumText,
        string? AuthoredByRadiologistName,
        DateTime AuthoredAt
    );

    public record RadiologyReportResponse(
        Guid Id,
        Guid RadiologyStudyId,
        string ClinicalIndication,
        string Technique,
        string? ComparisonStudy,
        string Findings,
        string Impression,
        RadsClassificationType RadsClassificationType,
        string? RadsScore,
        bool IsCriticalFinding,
        string? CriticalFindingDescription,
        string? ReportedByRadiologistName,
        DateTime ReportedAt,
        IReadOnlyList<RadiologyReportAddendumResponse> Addenda
    );

    public record AcknowledgeCriticalImagingAlertRequest(
        string AcknowledgeNotes
    );

    public record RadiologyCriticalAlertResponse(
        Guid Id,
        Guid RadiologyStudyId,
        string CriticalFinding,
        DateTime AlertedAt,
        string? AcknowledgedByDoctorName,
        DateTime? AcknowledgedAt,
        string? AcknowledgeNotes
    );

    public record RadiologyReportPrintResponse(
        Guid StudyId,
        string AccessionNumber,
        string PatientName,
        string MedicalRecordNumber,
        string Gender,
        int Age,
        ModalityType ModalityType,
        string StudyDescription,
        DateTime ScheduledAt,
        DateTime? AcquiredAt,
        string? StudyInstanceUid,
        string? DicomViewerUrl,
        string? ReportedByRadiologistName,
        DateTime? ReportedAt,
        string ClinicalIndication,
        string Technique,
        string? ComparisonStudy,
        string Findings,
        string Impression,
        RadsClassificationType RadsClassificationType,
        string? RadsScore,
        bool IsCriticalFinding,
        string? CriticalFindingDescription,
        IReadOnlyList<RadiologyReportAddendumResponse> Addenda,
        string PrintableHtmlReport
    );
}

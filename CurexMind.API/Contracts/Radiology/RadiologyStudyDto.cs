using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Radiology
{
    public record ScheduleRadiologyStudyRequest(
        Guid PatientId,
        Guid? DiagnosticOrderId,
        ModalityType ModalityType,
        string StudyDescription,
        Guid? RoomId,
        DateTime ScheduledAt,
        StudyPriority Priority = StudyPriority.Routine
    );

    public record AcquireStudyRequest(
        string? StudyInstanceUid,
        int SeriesCount,
        int InstanceCount,
        double? RadiationDoseDlp,
        string? DicomViewerUrl
    );

    public record RadiologyStudyResponse(
        Guid Id,
        string AccessionNumber,
        string BarcodeString,
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        Guid? DiagnosticOrderId,
        ModalityType ModalityType,
        string StudyDescription,
        Guid? RoomId,
        string? RoomNumber,
        string? RoomName,
        DateTime ScheduledAt,
        StudyPriority Priority,
        RadiologyStudyStatus Status,
        string? StudyInstanceUid,
        int SeriesCount,
        int InstanceCount,
        double? RadiationDoseDlp,
        string? DicomViewerUrl,
        string? PerformedByRadiographerName,
        DateTime? AcquiredAt
    );

    public record ModalityWorklistFilterRequest(
        ModalityType? ModalityType = null,
        RadiologyStudyStatus? Status = null,
        DateTime? Date = null
    );
}

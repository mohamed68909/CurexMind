using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Telemedicine
{
    public record CreateTelemedicineSessionRequest(
        Guid PatientId,
        Guid DoctorId,
        Guid? AppointmentId,
        DateTime ScheduledStartTime,
        VirtualRoomProvider Provider
    );

    public record PatientCheckInRequest(
        bool AgreeToInformedConsent,
        string? PatientDeviceNotes
    );

    public record CompleteConsultationRequest(
        string DoctorConsultationNotes,
        Guid? PrescriptionId,
        decimal ConsultationFeeEGP
    );

    public record TelemedicineSessionResponse(
        Guid Id,
        string SessionCode,
        Guid? AppointmentId,
        Guid PatientId,
        string? PatientName,
        Guid DoctorId,
        string? DoctorName,
        DateTime ScheduledStartTime,
        DateTime? ActualStartTime,
        DateTime? ActualEndTime,
        int DurationMinutes,
        TelemedicineSessionStatus Status,
        VirtualRoomProvider Provider,
        string RoomUrl,
        string MeetingToken,
        bool InformedConsentObtained,
        DateTime? ConsentTimestamp,
        string? DoctorConsultationNotes,
        Guid? PrescriptionId,
        bool IsBilled
    );

    public record IngestRpmReadingRequest(
        Guid PatientId,
        RpmDeviceType DeviceType,
        string DeviceSerialNumber,
        decimal PrimaryValue,
        decimal? SecondaryValue,
        string UnitOfMeasure
    );

    public record AcknowledgeRpmAlertRequest(
        string ClinicianNotes
    );

    public record RpmReadingResponse(
        Guid Id,
        Guid PatientId,
        string? PatientName,
        RpmDeviceType DeviceType,
        string DeviceSerialNumber,
        DateTime RecordedAt,
        decimal PrimaryValue,
        decimal? SecondaryValue,
        string UnitOfMeasure,
        RpmAlertSeverity AlertSeverity,
        string? AlertMessage,
        bool IsAcknowledgedByClinician,
        string? AcknowledgedByStaffName,
        DateTime? AcknowledgedAt
    );
}

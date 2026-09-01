using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.DoctorWorkflow
{
    public record CheckInPatientQueueRequest(
        Guid PatientId,
        Guid DoctorId,
        Guid ClinicId,
        Guid? AppointmentId = null,
        string? Notes = null
    );

    public record PatientQueueResponse(
        Guid Id,
        Guid PatientId,
        string PatientName,
        string MedicalRecordNumber,
        Guid DoctorId,
        string DoctorName,
        Guid ClinicId,
        string ClinicName,
        Guid? AppointmentId,
        int QueueNumber,
        QueueStatus Status,
        DateTime QueueDate,
        DateTime CheckInTime,
        DateTime? CalledTime,
        DateTime? ConsultationStartTime,
        DateTime? ConsultationEndTime,
        string? Notes
    );

    public record DoctorQueueSummaryResponse(
        Guid DoctorId,
        string DoctorName,
        DateTime Date,
        int TotalWaiting,
        int TotalInConsultation,
        int TotalCompleted,
        int TotalNoShow,
        PatientQueueResponse? CurrentPatient,
        IReadOnlyList<PatientQueueResponse> Queue
    );
}

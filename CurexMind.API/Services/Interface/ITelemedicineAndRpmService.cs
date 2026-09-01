using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Telemedicine;

namespace CurexMind.API.Services.Interface
{
    public interface ITelemedicineAndRpmService
    {
        // TASK-113, TASK-114, TASK-115, TASK-118, TASK-120: Virtual Consultations Lifecycle & Direct Billing
        Task<Result<TelemedicineSessionResponse>> CreateSessionAsync(CreateTelemedicineSessionRequest request, CancellationToken cancellationToken = default);
        Task<Result<TelemedicineSessionResponse>> PatientCheckInAsync(Guid sessionId, PatientCheckInRequest request, CancellationToken cancellationToken = default);
        Task<Result<TelemedicineSessionResponse>> StartConsultationAsync(Guid sessionId, string doctorUserId, CancellationToken cancellationToken = default);
        Task<Result<TelemedicineSessionResponse>> CompleteConsultationAsync(Guid sessionId, CompleteConsultationRequest request, string doctorUserId, CancellationToken cancellationToken = default);
        Task<Result<TelemedicineSessionResponse>> GetSessionByIdAsync(Guid sessionId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<TelemedicineSessionResponse>>> GetSessionsForDoctorAsync(Guid doctorId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<TelemedicineSessionResponse>>> GetSessionsForPatientAsync(Guid patientId, CancellationToken cancellationToken = default);

        // TASK-116 & TASK-117: Remote Patient Monitoring (RPM) Telemetry & Out-of-Range Alerts
        Task<Result<RpmReadingResponse>> IngestRpmReadingAsync(IngestRpmReadingRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<RpmReadingResponse>>> GetPatientRpmReadingsAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<RpmReadingResponse>>> GetActiveRpmAlertsAsync(CancellationToken cancellationToken = default);
        Task<Result<RpmReadingResponse>> AcknowledgeRpmAlertAsync(Guid readingId, AcknowledgeRpmAlertRequest request, string clinicianUserId, CancellationToken cancellationToken = default);
    }
}

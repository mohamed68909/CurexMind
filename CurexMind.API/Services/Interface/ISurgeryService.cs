using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Surgery;

namespace CurexMind.API.Services.Interface
{
    public interface ISurgeryService
    {
        // TASK-049: OR Booking & Conflict Prevention
        Task<Result<SurgeryBookingResponse>> BookSurgeryAsync(BookSurgeryRequest request, CancellationToken cancellationToken = default);
        Task<Result<SurgeryBookingResponse>> GetSurgeryBookingByIdAsync(Guid bookingId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<OrTheaterScheduleResponse>>> GetOrTheaterSchedulesAsync(DateTime? date = null, Guid? roomId = null, CancellationToken cancellationToken = default);

        // TASK-050: Pre-Operative Assessment & Anesthesia Evaluation
        Task<Result<PreOpEvaluationResponse>> RecordPreOpEvaluationAsync(Guid surgeryBookingId, string doctorUserId, CreatePreOpEvaluationRequest request, CancellationToken cancellationToken = default);
        Task<Result<PreOpEvaluationResponse>> GetPreOpEvaluationAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default);

        // TASK-051: WHO Surgical Safety Checklist
        Task<Result<SurgicalSafetyChecklistResponse>> ExecuteSignInChecklistAsync(Guid surgeryBookingId, string nurseUserId, ExecuteSignInChecklistRequest request, CancellationToken cancellationToken = default);
        Task<Result<SurgicalSafetyChecklistResponse>> ExecuteTimeOutChecklistAsync(Guid surgeryBookingId, string nurseUserId, ExecuteTimeOutChecklistRequest request, CancellationToken cancellationToken = default);
        Task<Result<SurgicalSafetyChecklistResponse>> ExecuteSignOutChecklistAsync(Guid surgeryBookingId, string nurseUserId, ExecuteSignOutChecklistRequest request, CancellationToken cancellationToken = default);
        Task<Result<SurgicalSafetyChecklistResponse>> GetSafetyChecklistAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default);

        // TASK-052: Intra-Operative Surgical Log
        Task<Result<IntraOpLogResponse>> RecordIntraOpLogAsync(Guid surgeryBookingId, CreateIntraOpLogRequest request, CancellationToken cancellationToken = default);
        Task<Result<IntraOpLogResponse>> GetIntraOpLogAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default);

        // TASK-053: Post-Anesthesia Care Unit (PACU) & Aldrete Scoring
        Task<Result<PacuRecordResponse>> RecordPacuRecoveryAsync(Guid surgeryBookingId, string nurseUserId, CreatePacuRecordRequest request, CancellationToken cancellationToken = default);
        Task<Result<PacuRecordResponse>> GetPacuRecordAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default);

        // TASK-054: Operative Report & Post-op Orders
        Task<Result<OperativeReportResponse>> RecordOperativeReportAsync(Guid surgeryBookingId, string doctorUserId, CreateOperativeReportRequest request, CancellationToken cancellationToken = default);
        Task<Result<OperativeReportResponse>> GetOperativeReportAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default);

        // TASK-055: Surgical Consumables & Implants
        Task<Result<SurgicalConsumableResponse>> AddSurgicalConsumableAsync(Guid surgeryBookingId, AddSurgicalConsumableRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<SurgicalConsumableResponse>>> GetSurgicalConsumablesAsync(Guid surgeryBookingId, CancellationToken cancellationToken = default);
    }
}

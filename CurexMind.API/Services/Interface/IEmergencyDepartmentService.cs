using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Emergency;

namespace CurexMind.API.Services.Interface
{
    public interface IEmergencyDepartmentService
    {
        // TASK-077: Rapid Registration & Accessioning
        Task<Result<EmergencyVisitResponse>> RegisterVisitAsync(RegisterEmergencyVisitRequest request, CancellationToken cancellationToken = default);
        Task<Result<EmergencyVisitResponse>> GetVisitByIdAsync(Guid visitId, CancellationToken cancellationToken = default);

        // TASK-078: ESI 1–5 Clinical Triage Scoring & Red-Flag Alerts
        Task<Result<EmergencyTriageAssessmentResponse>> RecordTriageAssessmentAsync(Guid visitId, string nurseUserId, RecordTriageAssessmentRequest request, CancellationToken cancellationToken = default);

        // TASK-079: Real-Time ED Tracking Board
        Task<Result<IReadOnlyList<EmergencyVisitResponse>>> GetTrackingBoardAsync(EmergencyTrackingBoardFilterRequest filter, CancellationToken cancellationToken = default);

        // TASK-080: Rapid Stat Orders & Nurse Execution
        Task<Result<EmergencyStatOrderResponse>> CreateStatOrderAsync(Guid visitId, Guid? doctorId, CreateStatOrderRequest request, CancellationToken cancellationToken = default);
        Task<Result<EmergencyStatOrderResponse>> ExecuteStatOrderAsync(Guid orderId, string nurseUserId, ExecuteStatOrderRequest request, CancellationToken cancellationToken = default);

        // TASK-081: Emergency Code Team Activation & Flow Sheet
        Task<Result<EmergencyCodeActivationResponse>> ActivateCodeTeamAsync(Guid visitId, string activatedByUserId, ActivateEmergencyCodeRequest request, CancellationToken cancellationToken = default);

        // TASK-082: Disposition Management & Transitions of Care
        Task<Result<EmergencyVisitResponse>> ExecuteDispositionAsync(Guid visitId, ExecuteDispositionRequest request, CancellationToken cancellationToken = default);

        // TASK-083: Formatted Printable Emergency Summary Report
        Task<Result<EmergencyPrintableSummaryResponse>> GeneratePrintableSummaryAsync(Guid visitId, CancellationToken cancellationToken = default);
    }
}

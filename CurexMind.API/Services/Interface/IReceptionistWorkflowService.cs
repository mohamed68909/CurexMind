using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.ReceptionistWorkflow;

namespace CurexMind.API.Services.Interface
{
    public interface IReceptionistWorkflowService
    {
        // TASK-028: Fast Multi-Index Search
        Task<Result<IReadOnlyList<FastPatientSearchResult>>> FastSearchPatientsAsync(string query, CancellationToken cancellationToken = default);

        // TASK-029: Quick Walk-in Registration & Immediate Queue Ticketing
        Task<Result<QuickWalkInResponse>> QuickRegisterWalkInPatientAsync(string receptionistUserId, QuickWalkInPatientRequest request, CancellationToken cancellationToken = default);

        // TASK-030: Appointment Check-In & Queue Token Generation
        Task<Result<QueueTokenResponse>> CheckInAppointmentAsync(Guid appointmentId, CheckInAppointmentRequest request, CancellationToken cancellationToken = default);

        // TASK-031: Doctor Availability Dashboard
        Task<Result<IReadOnlyList<ClinicAvailabilityOverview>>> GetDoctorAvailabilityDashboardAsync(CancellationToken cancellationToken = default);

        // TASK-032: Point-of-Sale Fee Collection & Receipt
        Task<Result<FrontDeskReceiptResponse>> CollectFrontDeskFeeAsync(string receptionistUserId, CollectFrontDeskFeeRequest request, CancellationToken cancellationToken = default);

        // TASK-033: No-Show Handling
        Task<Result> MarkAppointmentNoShowAsync(Guid appointmentId, string? reason = null, CancellationToken cancellationToken = default);

        // TASK-034: Cash Drawer Shift Management & Reconciliation
        Task<Result<CashDrawerShiftResponse>> OpenShiftAsync(string receptionistUserId, OpenCashDrawerShiftRequest request, CancellationToken cancellationToken = default);
        Task<Result<CashDrawerShiftResponse>> CloseShiftAsync(string receptionistUserId, CloseCashDrawerShiftRequest request, CancellationToken cancellationToken = default);
        Task<Result<CashDrawerShiftResponse>> GetCurrentShiftAsync(string receptionistUserId, CancellationToken cancellationToken = default);
    }
}

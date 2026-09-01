using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Inpatient;

namespace CurexMind.API.Services.Interface
{
    public interface IInpatientService
    {
        // TASK-042: Admission Workflow
        Task<Result<InpatientStayResponse>> AdmitPatientAsync(AdmitPatientRequest request, CancellationToken cancellationToken = default);
        Task<Result<InpatientStayResponse>> GetStayByIdAsync(Guid stayId, CancellationToken cancellationToken = default);

        // TASK-043: Interactive Ward & Bed Map
        Task<Result<IReadOnlyList<WardBedMapResponse>>> GetWardBedOccupancyMapAsync(Guid? clinicId = null, CancellationToken cancellationToken = default);

        // TASK-044: Care Rounds & Shift Handover
        Task<Result<InpatientRoundNoteResponse>> RecordCareRoundNoteAsync(Guid stayId, string nurseStaffId, CreateInpatientRoundNoteRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<InpatientRoundNoteResponse>>> GetCareRoundNotesAsync(Guid stayId, CancellationToken cancellationToken = default);

        // TASK-045: Electronic Medication Administration Record (eMAR)
        Task<Result<InpatientMarItemResponse>> ScheduleMarItemAsync(Guid stayId, ScheduleMarItemRequest request, CancellationToken cancellationToken = default);
        Task<Result<InpatientMarItemResponse>> AdministerMarItemAsync(Guid marItemId, string nurseStaffId, AdministerMarItemRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<InpatientMarItemResponse>>> GetMarItemsAsync(Guid stayId, CancellationToken cancellationToken = default);

        // TASK-046: Room & Bed Transfer
        Task<Result<BedTransferResponse>> TransferBedAsync(Guid stayId, string staffUserId, TransferBedRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<BedTransferResponse>>> GetBedTransferHistoryAsync(Guid stayId, CancellationToken cancellationToken = default);

        // TASK-047: Bed Housekeeping & Sanitization Lifecycle
        Task<Result<bool>> UpdateBedHousekeepingStatusAsync(Guid bedId, UpdateBedHousekeepingRequest request, CancellationToken cancellationToken = default);

        // TASK-048: Inpatient Discharge & Summary
        Task<Result<DischargeSummaryResponse>> DischargePatientAsync(Guid stayId, string doctorUserId, DischargePatientRequest request, CancellationToken cancellationToken = default);
    }
}

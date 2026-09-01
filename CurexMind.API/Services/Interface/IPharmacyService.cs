using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Pharmacy;

namespace CurexMind.API.Services.Interface
{
    public interface IPharmacyService
    {
        // TASK-070, TASK-073, TASK-074: Master Catalog, Batches & Low-Stock Alerts
        Task<Result<MedicationCatalogItemResponse>> CreateMedicationAsync(CreateMedicationCatalogItemRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<MedicationCatalogItemResponse>>> GetMedicationsAsync(string? searchTerm = null, bool lowStockOnly = false, CancellationToken cancellationToken = default);
        Task<Result<MedicationCatalogItemResponse>> GetMedicationByIdAsync(Guid medicationId, CancellationToken cancellationToken = default);
        Task<Result<MedicationInventoryBatchResponse>> ReplenishBatchAsync(ReplenishInventoryBatchRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<MedicationInventoryBatchResponse>>> GetMedicationBatchesAsync(Guid medicationId, CancellationToken cancellationToken = default);

        // TASK-072: Drug-Drug Interaction (DDI) & Patient Allergy Cross-Check
        Task<Result<InteractionCheckResponse>> CheckInteractionsAsync(Guid prescriptionId, CancellationToken cancellationToken = default);

        // TASK-071: Prescription Dispensing & Atomic FIFO Stock Allocation
        Task<Result<PrescriptionDispenseOrderResponse>> DispensePrescriptionAsync(Guid prescriptionId, string pharmacistUserId, DispensePrescriptionRequest request, CancellationToken cancellationToken = default);
        Task<Result<PrescriptionDispenseOrderResponse>> GetDispenseOrderByIdAsync(Guid orderId, CancellationToken cancellationToken = default);

        // TASK-075: Controlled Substance Narcotic Register & Dual Signoff
        Task<Result<IReadOnlyList<ControlledSubstanceLogResponse>>> GetControlledSubstanceLogsAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);

        // TASK-076: Bilingual Printable Dispensing Labels
        Task<Result<IReadOnlyList<PharmacyDispensingLabelDto>>> GenerateDispensingLabelsAsync(Guid dispenseOrderId, CancellationToken cancellationToken = default);
    }
}

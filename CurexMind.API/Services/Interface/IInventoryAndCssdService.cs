using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Inventory;

namespace CurexMind.API.Services.Interface
{
    public interface IInventoryAndCssdService
    {
        // TASK-098 & TASK-099: Multi-Warehouse & Item Master with FEFO Batches
        Task<Result<WarehouseResponse>> CreateWarehouseAsync(CreateWarehouseRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<WarehouseResponse>>> GetWarehousesAsync(CancellationToken cancellationToken = default);
        Task<Result<InventoryItemResponse>> CreateInventoryItemAsync(CreateInventoryItemRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<InventoryItemResponse>>> GetInventoryItemsAsync(CancellationToken cancellationToken = default);
        Task<Result<StockBatchResponse>> ReceiveStockBatchAsync(ReceiveStockBatchRequest request, string userId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<StockBatchResponse>>> GetBatchesForWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);

        // TASK-100: Purchase Order (PO) & GRN Lifecycle
        Task<Result<PurchaseOrderResponse>> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken cancellationToken = default);
        Task<Result<PurchaseOrderResponse>> ApprovePurchaseOrderAsync(Guid poId, string approverUserId, CancellationToken cancellationToken = default);
        Task<Result<PurchaseOrderResponse>> ReceivePurchaseOrderAsync(Guid poId, ReceivePurchaseOrderRequest request, string receiverUserId, CancellationToken cancellationToken = default);
        Task<Result<PurchaseOrderResponse>> GetPurchaseOrderByIdAsync(Guid poId, CancellationToken cancellationToken = default);

        // TASK-101: Reorder Level & Safety Stock Alerts
        Task<Result<IReadOnlyList<InventoryItemResponse>>> GetLowStockAlertsAsync(CancellationToken cancellationToken = default);

        // TASK-102: Central Sterile Services Department (CSSD) Autoclave Sterilization
        Task<Result<CssdCycleResponse>> RecordCssdCycleAsync(CreateCssdCycleRequest request, string operatorUserId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<CssdCycleResponse>>> GetCssdCyclesAsync(CancellationToken cancellationToken = default);

        // TASK-103: Biomedical Equipment Registry, Maintenance & Calibration
        Task<Result<BiomedicalAssetResponse>> CreateBiomedicalAssetAsync(CreateBiomedicalAssetRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<BiomedicalAssetResponse>>> GetBiomedicalAssetsAsync(CancellationToken cancellationToken = default);
        Task<Result<BiomedicalMaintenanceLogResponse>> AddMaintenanceLogAsync(Guid assetId, CreateBiomedicalMaintenanceLogRequest request, CancellationToken cancellationToken = default);

        // TASK-104: Clinical Department Consumption & Direct Billing Integration
        Task<Result<ConsumptionResponse>> LogConsumptionAndBillAsync(LogConsumptionAndBillRequest request, string staffUserId, CancellationToken cancellationToken = default);
    }
}

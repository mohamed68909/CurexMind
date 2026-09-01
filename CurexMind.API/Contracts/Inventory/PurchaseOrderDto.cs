using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Inventory
{
    public record CreatePurchaseOrderItemRequest(
        Guid InventoryItemId,
        int QuantityOrdered,
        decimal UnitCostEGP
    );

    public record CreatePurchaseOrderRequest(
        string SupplierName,
        string? SupplierContact,
        string? Notes,
        IReadOnlyList<CreatePurchaseOrderItemRequest> Items
    );

    public record PurchaseOrderItemResponse(
        Guid Id,
        Guid InventoryItemId,
        string ItemName,
        string ItemCode,
        int QuantityOrdered,
        int QuantityReceived,
        decimal UnitCostEGP,
        decimal TotalCostEGP
    );

    public record PurchaseOrderResponse(
        Guid Id,
        string PoNumber,
        string SupplierName,
        string? SupplierContact,
        PurchaseOrderStatus Status,
        DateTime OrderDate,
        string? ApprovedByUserName,
        DateTime? ApprovedAt,
        decimal TotalEstimatedCostEGP,
        string? Notes,
        IReadOnlyList<PurchaseOrderItemResponse> Items
    );

    public record ReceivePurchaseOrderRequest(
        Guid ReceivingWarehouseId,
        string BatchNumberPrefix,
        DateTime BatchExpiryDate
    );

    public record CreateCssdCycleRequest(
        string AutoclaveMachineId,
        SterilizationMethod Method,
        decimal SterilizationTemperatureC,
        decimal SterilizationPressurePsi,
        int CycleDurationMinutes,
        bool BiologicalIndicatorPassed,
        bool ChemicalIndicatorPassed,
        int SterilePacksCount,
        string? Notes
    );

    public record CssdCycleResponse(
        Guid Id,
        string CycleNumber,
        string AutoclaveMachineId,
        SterilizationMethod Method,
        decimal SterilizationTemperatureC,
        decimal SterilizationPressurePsi,
        DateTime CycleStartTime,
        DateTime CycleEndTime,
        SterilizationCycleResult CycleResult,
        bool BiologicalIndicatorPassed,
        bool ChemicalIndicatorPassed,
        string? OperatorName,
        int SterilePacksCount,
        DateTime SterileExpiryDate,
        string? Notes
    );

    public record CreateBiomedicalAssetRequest(
        string AssetTag,
        string EquipmentName,
        string Model,
        string SerialNumber,
        string Manufacturer,
        string DepartmentLocation,
        DateTime? NextMaintenanceDueDate,
        DateTime? NextCalibrationDueDate
    );

    public record CreateBiomedicalMaintenanceLogRequest(
        BiomedicalMaintenanceType MaintenanceType,
        string TechnicianName,
        string? VendorName,
        string? CalibrationCertificateNumber,
        bool PassedSafetyInspection,
        string? WorkNotes,
        decimal CostEGP,
        DateTime? NextScheduledServiceDate
    );

    public record BiomedicalMaintenanceLogResponse(
        Guid Id,
        Guid BiomedicalAssetId,
        BiomedicalMaintenanceType MaintenanceType,
        DateTime ServiceDate,
        string TechnicianName,
        string? VendorName,
        string? CalibrationCertificateNumber,
        bool PassedSafetyInspection,
        string? WorkNotes,
        decimal CostEGP
    );

    public record BiomedicalAssetResponse(
        Guid Id,
        string AssetTag,
        string EquipmentName,
        string Model,
        string SerialNumber,
        string Manufacturer,
        string DepartmentLocation,
        BiomedicalEquipmentStatus Status,
        DateTime? LastMaintenanceDate,
        DateTime? NextMaintenanceDueDate,
        DateTime? LastCalibrationDate,
        DateTime? NextCalibrationDueDate,
        IReadOnlyList<BiomedicalMaintenanceLogResponse> MaintenanceLogs
    );
}

using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Inventory
{
    public record CreateWarehouseRequest(
        string Code,
        string Name,
        WarehouseLocationType LocationType
    );

    public record WarehouseResponse(
        Guid Id,
        string Code,
        string Name,
        WarehouseLocationType LocationType,
        bool IsActive
    );

    public record CreateInventoryItemRequest(
        string ItemCode,
        string Name,
        InventoryCategory Category,
        string UnitOfMeasure,
        int ReorderLevelQuantity,
        int SafetyStockQuantity,
        decimal StandardCostEGP
    );

    public record InventoryItemResponse(
        Guid Id,
        string ItemCode,
        string Name,
        InventoryCategory Category,
        string UnitOfMeasure,
        int ReorderLevelQuantity,
        int SafetyStockQuantity,
        decimal StandardCostEGP,
        int TotalQuantityOnHand,
        bool IsLowStock,
        bool IsActive
    );

    public record ReceiveStockBatchRequest(
        Guid WarehouseId,
        Guid InventoryItemId,
        string BatchNumber,
        DateTime ExpiryDate,
        int Quantity,
        decimal UnitPriceEGP,
        string ReferenceNumber,
        string? Notes
    );

    public record StockBatchResponse(
        Guid Id,
        Guid WarehouseId,
        string WarehouseName,
        Guid InventoryItemId,
        string ItemName,
        string BatchNumber,
        DateTime ExpiryDate,
        int QuantityOnHand,
        decimal UnitPriceEGP
    );

    public record LogConsumptionAndBillRequest(
        Guid WarehouseId,
        Guid InventoryItemId,
        int Quantity,
        Guid PatientId,
        Guid? StayId,
        Guid? SurgeryBookingId,
        string ClinicalNotes
    );

    public record ConsumptionResponse(
        Guid MovementId,
        Guid InventoryItemId,
        string ItemName,
        Guid WarehouseId,
        int QuantityConsumed,
        decimal TotalCostEGP,
        Guid? PatientBillingChargeId
    );
}

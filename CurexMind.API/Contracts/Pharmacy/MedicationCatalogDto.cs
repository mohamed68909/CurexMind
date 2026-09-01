using CurexMind.API.Enums;

namespace CurexMind.API.Contracts.Pharmacy
{
    public record CreateMedicationCatalogItemRequest(
        string TradeName,
        string GenericName,
        string? AtcCode,
        DosageForm DosageForm,
        string Strength,
        string Route,
        MedicationScheduleClass ScheduleClass,
        decimal UnitPriceEGP,
        int ReorderThreshold = 20
    );

    public record ReplenishInventoryBatchRequest(
        Guid MedicationCatalogItemId,
        Guid? ClinicId,
        string BatchNumber,
        DateTime ExpiryDate,
        int Quantity,
        decimal UnitCostEGP
    );

    public record MedicationCatalogItemResponse(
        Guid Id,
        string TradeName,
        string GenericName,
        string? AtcCode,
        DosageForm DosageForm,
        string Strength,
        string Route,
        MedicationScheduleClass ScheduleClass,
        decimal UnitPriceEGP,
        int ReorderThreshold,
        int TotalStockAvailable,
        bool IsLowStock,
        bool IsActive
    );

    public record MedicationInventoryBatchResponse(
        Guid Id,
        Guid MedicationCatalogItemId,
        string MedicationTradeName,
        Guid? ClinicId,
        string BatchNumber,
        DateTime ExpiryDate,
        int QuantityReceived,
        int QuantityAvailable,
        decimal UnitCostEGP,
        bool IsExpired
    );
}

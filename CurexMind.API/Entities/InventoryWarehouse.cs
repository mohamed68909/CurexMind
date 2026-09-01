using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class InventoryWarehouse : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Code { get; set; } = string.Empty; // e.g. "WH-MAIN", "WH-OR"
        public string Name { get; set; } = string.Empty;
        public WarehouseLocationType LocationType { get; set; } = WarehouseLocationType.CentralWarehouse;
        public bool IsActive { get; set; } = true;

        public ICollection<InventoryStockBatch> StockBatches { get; set; } = new List<InventoryStockBatch>();
    }

    public class InventoryItem : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string ItemCode { get; set; } = string.Empty; // e.g. "MED-SUT-001"
        public string Name { get; set; } = string.Empty;
        public InventoryCategory Category { get; set; } = InventoryCategory.SurgicalConsumable;
        public string UnitOfMeasure { get; set; } = "Box"; // Box, Piece, Vial, Pack
        public int ReorderLevelQuantity { get; set; } = 10;
        public int SafetyStockQuantity { get; set; } = 5;
        public decimal StandardCostEGP { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<InventoryStockBatch> StockBatches { get; set; } = new List<InventoryStockBatch>();
    }

    public class InventoryStockBatch : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid InventoryItemId { get; set; }
        public InventoryItem? InventoryItem { get; set; }

        public Guid WarehouseId { get; set; }
        public InventoryWarehouse? Warehouse { get; set; }

        public string BatchNumber { get; set; } = string.Empty; // e.g. "LOT-2026-X89"
        public DateTime ExpiryDate { get; set; }
        public int QuantityOnHand { get; set; }
        public decimal UnitPriceEGP { get; set; }
    }

    public class StockMovementLedger : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid InventoryItemId { get; set; }
        public InventoryItem? InventoryItem { get; set; }

        public Guid WarehouseId { get; set; }
        public InventoryWarehouse? Warehouse { get; set; }

        public string BatchNumber { get; set; } = string.Empty;
        public StockMovementType MovementType { get; set; }
        public int QuantityChanged { get; set; } // Positive for incoming, negative for outgoing
        public string ReferenceNumber { get; set; } = string.Empty; // PO number, Transfer ID, Patient MRN
        public string? PerformedByUserId { get; set; }
        public ApplicationUser? PerformedByUser { get; set; }
        public DateTime MovedAt { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
    }
}

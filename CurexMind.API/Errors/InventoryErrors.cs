using CurexMind.API.Abstractions;

namespace CurexMind.API.Errors
{
    public static class InventoryErrors
    {
        public static readonly Error WarehouseNotFound =
            new("Inventory.WarehouseNotFound", "The specified inventory warehouse was not found.");

        public static readonly Error ItemNotFound =
            new("Inventory.ItemNotFound", "The specified inventory item was not found.");

        public static readonly Error BatchNotFound =
            new("Inventory.BatchNotFound", "The specified stock batch was not found.");

        public static readonly Error InsufficientStock =
            new("Inventory.InsufficientStock", "Insufficient stock available in the specified warehouse location.");

        public static readonly Error PurchaseOrderNotFound =
            new("Inventory.PurchaseOrderNotFound", "The specified purchase order was not found.");

        public static readonly Error InvalidPoStatus =
            new("Inventory.InvalidPoStatus", "The purchase order is not in a valid state for this operation.");

        public static readonly Error CssdCycleNotFound =
            new("Inventory.CssdCycleNotFound", "The specified CSSD sterilization cycle was not found.");

        public static readonly Error AssetNotFound =
            new("Inventory.AssetNotFound", "The specified biomedical equipment asset was not found.");
    }
}

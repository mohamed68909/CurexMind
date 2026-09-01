using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class PurchaseOrder : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string PoNumber { get; set; } = string.Empty; // e.g. "PO-202608-00001"
        public string SupplierName { get; set; } = string.Empty;
        public string? SupplierContact { get; set; }
        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public string? ApprovedByUserId { get; set; }
        public ApplicationUser? ApprovedByUser { get; set; }
        public DateTime? ApprovedAt { get; set; }

        public decimal TotalEstimatedCostEGP { get; set; }
        public string? Notes { get; set; }

        public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    }

    public class PurchaseOrderItem : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PurchaseOrderId { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }

        public Guid InventoryItemId { get; set; }
        public InventoryItem? InventoryItem { get; set; }

        public int QuantityOrdered { get; set; }
        public int QuantityReceived { get; set; }
        public decimal UnitCostEGP { get; set; }
    }

    public class CssdSterilizationCycle : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string CycleNumber { get; set; } = string.Empty; // e.g. "CSSD-202608-C012"
        public string AutoclaveMachineId { get; set; } = string.Empty; // e.g. "AUTOCLAVE-01"
        public SterilizationMethod Method { get; set; } = SterilizationMethod.SteamAutoclave;

        public decimal SterilizationTemperatureC { get; set; } = 134.0m;
        public decimal SterilizationPressurePsi { get; set; } = 30.5m;

        public DateTime CycleStartTime { get; set; } = DateTime.UtcNow;
        public DateTime CycleEndTime { get; set; } = DateTime.UtcNow.AddMinutes(45);

        public SterilizationCycleResult CycleResult { get; set; } = SterilizationCycleResult.Passed;
        public bool BiologicalIndicatorPassed { get; set; } = true;
        public bool ChemicalIndicatorPassed { get; set; } = true;

        public string? OperatorStaffUserId { get; set; }
        public ApplicationUser? OperatorStaffUser { get; set; }

        public int SterilePacksCount { get; set; }
        public DateTime SterileExpiryDate { get; set; } = DateTime.UtcNow.AddMonths(1);

        public string? Notes { get; set; }
    }

    public class BiomedicalAsset : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string AssetTag { get; set; } = string.Empty; // e.g. "BIO-DEFIB-001"
        public string EquipmentName { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string DepartmentLocation { get; set; } = string.Empty; // "ICU", "OR Suite 1", "Emergency Bay 3"

        public BiomedicalEquipmentStatus Status { get; set; } = BiomedicalEquipmentStatus.Operational;

        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDueDate { get; set; }

        public DateTime? LastCalibrationDate { get; set; }
        public DateTime? NextCalibrationDueDate { get; set; }

        public ICollection<BiomedicalMaintenanceLog> MaintenanceLogs { get; set; } = new List<BiomedicalMaintenanceLog>();
    }

    public class BiomedicalMaintenanceLog : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid BiomedicalAssetId { get; set; }
        public BiomedicalAsset? BiomedicalAsset { get; set; }

        public BiomedicalMaintenanceType MaintenanceType { get; set; }
        public DateTime ServiceDate { get; set; } = DateTime.UtcNow;

        public string TechnicianName { get; set; } = string.Empty;
        public string? VendorName { get; set; }
        public string? CalibrationCertificateNumber { get; set; }

        public bool PassedSafetyInspection { get; set; } = true;
        public string? WorkNotes { get; set; }
        public decimal CostEGP { get; set; }
    }
}

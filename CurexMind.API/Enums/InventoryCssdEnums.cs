namespace CurexMind.API.Enums
{
    public enum WarehouseLocationType
    {
        CentralWarehouse = 1,
        OperatingRoomSatellite = 2,
        EmergencyCrashCart = 3,
        InpatientWardStore = 4,
        LaboratoryStore = 5
    }

    public enum InventoryCategory
    {
        SurgicalConsumable = 1,
        PharmaceuticalSupply = 2,
        LaboratoryReagent = 3,
        PPE_Safety = 4,
        WoundCare = 5,
        SterileInstrumentTray = 6
    }

    public enum PurchaseOrderStatus
    {
        Draft = 1,
        Approved = 2,
        PartiallyReceived = 3,
        FullyReceived = 4,
        Cancelled = 5
    }

    public enum StockMovementType
    {
        PurchaseReceipt = 1,
        InternalTransfer = 2,
        DepartmentConsumption = 3,
        SterilizationCycle = 4,
        DisposalExpired = 5,
        InventoryAdjustment = 6
    }

    public enum SterilizationMethod
    {
        SteamAutoclave = 1,
        EthyleneOxide_EtO = 2,
        HydrogenPeroxidePlasma = 3
    }

    public enum SterilizationCycleResult
    {
        Passed = 1,
        Failed_BiologicalIndicator = 2,
        Failed_TemperaturePressureDrop = 3,
        Aborted = 4
    }

    public enum BiomedicalMaintenanceType
    {
        PreventiveMaintenance = 1,
        Calibration = 2,
        CorrectiveRepair = 3,
        ElectricalSafetyInspection = 4
    }

    public enum BiomedicalEquipmentStatus
    {
        Operational = 1,
        UnderMaintenance = 2,
        CalibrationDue = 3,
        Decommissioned = 4
    }
}

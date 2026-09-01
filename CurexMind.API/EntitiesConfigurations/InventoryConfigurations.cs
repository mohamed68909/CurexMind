using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class InventoryWarehouseConfiguration : IEntityTypeConfiguration<InventoryWarehouse>
    {
        public void Configure(EntityTypeBuilder<InventoryWarehouse> builder)
        {
            builder.ToTable("InventoryWarehouses");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();

            builder.HasIndex(x => x.Code).IsUnique();
        }
    }

    public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
    {
        public void Configure(EntityTypeBuilder<InventoryItem> builder)
        {
            builder.ToTable("InventoryItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ItemCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
            builder.Property(x => x.UnitOfMeasure).HasMaxLength(50).IsRequired();
            builder.Property(x => x.StandardCostEGP).HasPrecision(18, 2);

            builder.HasIndex(x => x.ItemCode).IsUnique();
            builder.HasIndex(x => x.Category);
        }
    }

    public class InventoryStockBatchConfiguration : IEntityTypeConfiguration<InventoryStockBatch>
    {
        public void Configure(EntityTypeBuilder<InventoryStockBatch> builder)
        {
            builder.ToTable("InventoryStockBatches");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.BatchNumber).HasMaxLength(100).IsRequired();
            builder.Property(x => x.UnitPriceEGP).HasPrecision(18, 2);

            builder.HasOne(x => x.InventoryItem)
                .WithMany(i => i.StockBatches)
                .HasForeignKey(x => x.InventoryItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Warehouse)
                .WithMany(w => w.StockBatches)
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.WarehouseId, x.InventoryItemId, x.BatchNumber });
            builder.HasIndex(x => x.ExpiryDate);
        }
    }

    public class StockMovementLedgerConfiguration : IEntityTypeConfiguration<StockMovementLedger>
    {
        public void Configure(EntityTypeBuilder<StockMovementLedger> builder)
        {
            builder.ToTable("StockMovementLedgers");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.BatchNumber).HasMaxLength(100).IsRequired();
            builder.Property(x => x.ReferenceNumber).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(1000);

            builder.HasOne(x => x.InventoryItem)
                .WithMany()
                .HasForeignKey(x => x.InventoryItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Warehouse)
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PerformedByUser)
                .WithMany()
                .HasForeignKey(x => x.PerformedByUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.WarehouseId, x.InventoryItemId });
            builder.HasIndex(x => x.MovedAt);
        }
    }

    public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
        {
            builder.ToTable("PurchaseOrders");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PoNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.SupplierName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.SupplierContact).HasMaxLength(200);
            builder.Property(x => x.TotalEstimatedCostEGP).HasPrecision(18, 2);
            builder.Property(x => x.Notes).HasMaxLength(1000);

            builder.HasOne(x => x.ApprovedByUser)
                .WithMany()
                .HasForeignKey(x => x.ApprovedByUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.PoNumber).IsUnique();
            builder.HasIndex(x => x.Status);
        }
    }

    public class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderItem> builder)
        {
            builder.ToTable("PurchaseOrderItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.UnitCostEGP).HasPrecision(18, 2);

            builder.HasOne(x => x.PurchaseOrder)
                .WithMany(p => p.Items)
                .HasForeignKey(x => x.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.InventoryItem)
                .WithMany()
                .HasForeignKey(x => x.InventoryItemId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class CssdSterilizationCycleConfiguration : IEntityTypeConfiguration<CssdSterilizationCycle>
    {
        public void Configure(EntityTypeBuilder<CssdSterilizationCycle> builder)
        {
            builder.ToTable("CssdSterilizationCycles");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CycleNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.AutoclaveMachineId).HasMaxLength(50).IsRequired();
            builder.Property(x => x.SterilizationTemperatureC).HasPrecision(6, 2);
            builder.Property(x => x.SterilizationPressurePsi).HasPrecision(6, 2);
            builder.Property(x => x.Notes).HasMaxLength(1000);

            builder.HasOne(x => x.OperatorStaffUser)
                .WithMany()
                .HasForeignKey(x => x.OperatorStaffUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.CycleNumber).IsUnique();
            builder.HasIndex(x => x.CycleResult);
        }
    }

    public class BiomedicalAssetConfiguration : IEntityTypeConfiguration<BiomedicalAsset>
    {
        public void Configure(EntityTypeBuilder<BiomedicalAsset> builder)
        {
            builder.ToTable("BiomedicalAssets");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AssetTag).HasMaxLength(50).IsRequired();
            builder.Property(x => x.EquipmentName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Model).HasMaxLength(100).IsRequired();
            builder.Property(x => x.SerialNumber).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Manufacturer).HasMaxLength(100).IsRequired();
            builder.Property(x => x.DepartmentLocation).HasMaxLength(100).IsRequired();

            builder.HasIndex(x => x.AssetTag).IsUnique();
            builder.HasIndex(x => x.Status);
        }
    }

    public class BiomedicalMaintenanceLogConfiguration : IEntityTypeConfiguration<BiomedicalMaintenanceLog>
    {
        public void Configure(EntityTypeBuilder<BiomedicalMaintenanceLog> builder)
        {
            builder.ToTable("BiomedicalMaintenanceLogs");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TechnicianName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.VendorName).HasMaxLength(200);
            builder.Property(x => x.CalibrationCertificateNumber).HasMaxLength(100);
            builder.Property(x => x.CostEGP).HasPrecision(18, 2);
            builder.Property(x => x.WorkNotes).HasMaxLength(1000);

            builder.HasOne(x => x.BiomedicalAsset)
                .WithMany(a => a.MaintenanceLogs)
                .HasForeignKey(x => x.BiomedicalAssetId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.BiomedicalAssetId);
            builder.HasIndex(x => x.ServiceDate);
        }
    }
}

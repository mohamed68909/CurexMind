using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class MedicationCatalogItemConfiguration : IEntityTypeConfiguration<MedicationCatalogItem>
    {
        public void Configure(EntityTypeBuilder<MedicationCatalogItem> builder)
        {
            builder.ToTable("MedicationCatalogItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TradeName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.GenericName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.AtcCode).HasMaxLength(50);
            builder.Property(x => x.Strength).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Route).HasMaxLength(100).IsRequired();
            builder.Property(x => x.UnitPriceEGP).HasPrecision(18, 2);

            builder.HasIndex(x => x.TradeName);
            builder.HasIndex(x => x.GenericName);
            builder.HasIndex(x => x.AtcCode);
        }
    }

    public class MedicationInventoryBatchConfiguration : IEntityTypeConfiguration<MedicationInventoryBatch>
    {
        public void Configure(EntityTypeBuilder<MedicationInventoryBatch> builder)
        {
            builder.ToTable("MedicationInventoryBatches");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.BatchNumber).HasMaxLength(100).IsRequired();
            builder.Property(x => x.UnitCostEGP).HasPrecision(18, 2);

            builder.HasOne(x => x.MedicationCatalogItem)
                .WithMany(m => m.Batches)
                .HasForeignKey(x => x.MedicationCatalogItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Clinic)
                .WithMany()
                .HasForeignKey(x => x.ClinicId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.MedicationCatalogItemId, x.ExpiryDate });
        }
    }

    public class PrescriptionDispenseOrderConfiguration : IEntityTypeConfiguration<PrescriptionDispenseOrder>
    {
        public void Configure(EntityTypeBuilder<PrescriptionDispenseOrder> builder)
        {
            builder.ToTable("PrescriptionDispenseOrders");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TotalCostEGP).HasPrecision(18, 2);
            builder.Property(x => x.DispenseNotes).HasMaxLength(1000);

            builder.HasOne(x => x.Prescription)
                .WithMany()
                .HasForeignKey(x => x.PrescriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PharmacistUser)
                .WithMany()
                .HasForeignKey(x => x.PharmacistUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.WitnessUser)
                .WithMany()
                .HasForeignKey(x => x.WitnessUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.PrescriptionId);
        }
    }

    public class PrescriptionDispenseItemConfiguration : IEntityTypeConfiguration<PrescriptionDispenseItem>
    {
        public void Configure(EntityTypeBuilder<PrescriptionDispenseItem> builder)
        {
            builder.ToTable("PrescriptionDispenseItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.UnitPriceEGP).HasPrecision(18, 2);
            builder.Property(x => x.InstructionsArabic).HasMaxLength(500);
            builder.Property(x => x.InstructionsEnglish).HasMaxLength(500);

            builder.HasOne(x => x.PrescriptionDispenseOrder)
                .WithMany(o => o.Items)
                .HasForeignKey(x => x.PrescriptionDispenseOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.PrescriptionItem)
                .WithMany()
                .HasForeignKey(x => x.PrescriptionItemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.MedicationCatalogItem)
                .WithMany()
                .HasForeignKey(x => x.MedicationCatalogItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Batch)
                .WithMany()
                .HasForeignKey(x => x.BatchId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class ControlledSubstanceLogConfiguration : IEntityTypeConfiguration<ControlledSubstanceLog>
    {
        public void Configure(EntityTypeBuilder<ControlledSubstanceLog> builder)
        {
            builder.ToTable("ControlledSubstanceLogs");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Notes).HasMaxLength(500);

            builder.HasOne(x => x.Prescription)
                .WithMany()
                .HasForeignKey(x => x.PrescriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.MedicationCatalogItem)
                .WithMany()
                .HasForeignKey(x => x.MedicationCatalogItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.OrderingDoctor)
                .WithMany()
                .HasForeignKey(x => x.OrderingDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.DispensingPharmacist)
                .WithMany()
                .HasForeignKey(x => x.DispensingPharmacistId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.WitnessStaff)
                .WithMany()
                .HasForeignKey(x => x.WitnessStaffId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.MedicationCatalogItemId, x.DispensedAt });
        }
    }
}

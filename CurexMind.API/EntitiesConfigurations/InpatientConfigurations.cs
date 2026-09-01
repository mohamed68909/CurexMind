using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class BedConfiguration : IEntityTypeConfiguration<Bed>
    {
        public void Configure(EntityTypeBuilder<Bed> builder)
        {
            builder.ToTable("Beds");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.BedNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(500);
            builder.Property(x => x.DailyRateEGP).HasPrecision(18, 2);

            builder.HasOne(x => x.Room)
                .WithMany(r => r.Beds)
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.RoomId, x.BedNumber }).IsUnique();
        }
    }

    public class InpatientRoundNoteConfiguration : IEntityTypeConfiguration<InpatientRoundNote>
    {
        public void Configure(EntityTypeBuilder<InpatientRoundNote> builder)
        {
            builder.ToTable("InpatientRoundNotes");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ShiftName).HasMaxLength(50).IsRequired();
            builder.Property(x => x.DietStatus).HasMaxLength(100);
            builder.Property(x => x.MobilityStatus).HasMaxLength(100);
            builder.Property(x => x.IvLinesCatheters).HasMaxLength(300);
            builder.Property(x => x.ProgressNotes).HasMaxLength(4000).IsRequired();

            builder.HasOne(x => x.Stay)
                .WithMany(s => s.RoundNotes)
                .HasForeignKey(x => x.StayId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.NurseStaff)
                .WithMany()
                .HasForeignKey(x => x.NurseStaffId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.StayId, x.RecordedAt });
        }
    }

    public class InpatientMarItemConfiguration : IEntityTypeConfiguration<InpatientMarItem>
    {
        public void Configure(EntityTypeBuilder<InpatientMarItem> builder)
        {
            builder.ToTable("InpatientMarItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MedicationName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Dosage).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(500);

            builder.HasOne(x => x.Stay)
                .WithMany(s => s.MarItems)
                .HasForeignKey(x => x.StayId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.PrescriptionItem)
                .WithMany()
                .HasForeignKey(x => x.PrescriptionItemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.AdministeredByNurse)
                .WithMany()
                .HasForeignKey(x => x.AdministeredByNurseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.StayId, x.ScheduledTime });
        }
    }

    public class BedTransferLogConfiguration : IEntityTypeConfiguration<BedTransferLog>
    {
        public void Configure(EntityTypeBuilder<BedTransferLog> builder)
        {
            builder.ToTable("BedTransferLogs");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TransferReason).HasMaxLength(500).IsRequired();

            builder.HasOne(x => x.Stay)
                .WithMany(s => s.TransferLogs)
                .HasForeignKey(x => x.StayId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.FromBed)
                .WithMany()
                .HasForeignKey(x => x.FromBedId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ToBed)
                .WithMany()
                .HasForeignKey(x => x.ToBedId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TransferredByStaff)
                .WithMany()
                .HasForeignKey(x => x.TransferredByStaffId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class DischargeSummaryConfiguration : IEntityTypeConfiguration<DischargeSummary>
    {
        public void Configure(EntityTypeBuilder<DischargeSummary> builder)
        {
            builder.ToTable("DischargeSummaries");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FinalDiagnosis).HasMaxLength(500).IsRequired();
            builder.Property(x => x.PrimaryIcd10Code).HasMaxLength(20);
            builder.Property(x => x.HospitalCourse).HasMaxLength(4000).IsRequired();
            builder.Property(x => x.DischargeMedications).HasMaxLength(2000);
            builder.Property(x => x.FollowUpInstructions).HasMaxLength(2000);

            builder.HasOne(x => x.Stay)
                .WithOne(s => s.DischargeSummary)
                .HasForeignKey<DischargeSummary>(x => x.StayId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.DischargedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.DischargedByDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

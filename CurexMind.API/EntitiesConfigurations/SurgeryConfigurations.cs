using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class SurgeryBookingConfiguration : IEntityTypeConfiguration<SurgeryBooking>
    {
        public void Configure(EntityTypeBuilder<SurgeryBooking> builder)
        {
            builder.ToTable("SurgeryBookings");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ProcedureName).HasMaxLength(300).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(1000);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Room)
                .WithMany()
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.LeadSurgeon)
                .WithMany()
                .HasForeignKey(x => x.LeadSurgeonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Anesthesiologist)
                .WithMany()
                .HasForeignKey(x => x.AnesthesiologistId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.RoomId, x.ScheduledStartTime, x.ScheduledEndTime });
            builder.HasIndex(x => new { x.LeadSurgeonId, x.ScheduledStartTime, x.ScheduledEndTime });
        }
    }

    public class PreOpEvaluationConfiguration : IEntityTypeConfiguration<PreOpEvaluation>
    {
        public void Configure(EntityTypeBuilder<PreOpEvaluation> builder)
        {
            builder.ToTable("PreOpEvaluations");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AirwayNotes).HasMaxLength(500);
            builder.Property(x => x.CardiacPulmonaryRisk).HasMaxLength(500);
            builder.Property(x => x.PreOpNotes).HasMaxLength(1000);

            builder.HasOne(x => x.SurgeryBooking)
                .WithOne(b => b.PreOpEvaluation)
                .HasForeignKey<PreOpEvaluation>(x => x.SurgeryBookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.EvaluatedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.EvaluatedByDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class SurgicalSafetyChecklistConfiguration : IEntityTypeConfiguration<SurgicalSafetyChecklist>
    {
        public void Configure(EntityTypeBuilder<SurgicalSafetyChecklist> builder)
        {
            builder.ToTable("SurgicalSafetyChecklists");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SignInNotes).HasMaxLength(500);
            builder.Property(x => x.TimeOutNotes).HasMaxLength(500);
            builder.Property(x => x.SignOutNotes).HasMaxLength(500);

            builder.HasOne(x => x.SurgeryBooking)
                .WithOne(b => b.SafetyChecklist)
                .HasForeignKey<SurgicalSafetyChecklist>(x => x.SurgeryBookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.SignInNurse)
                .WithMany()
                .HasForeignKey(x => x.SignInNurseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.TimeOutNurse)
                .WithMany()
                .HasForeignKey(x => x.TimeOutNurseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.SignOutNurse)
                .WithMany()
                .HasForeignKey(x => x.SignOutNurseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class IntraOpLogConfiguration : IEntityTypeConfiguration<IntraOpLog>
    {
        public void Configure(EntityTypeBuilder<IntraOpLog> builder)
        {
            builder.ToTable("IntraOpLogs");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SurgicalFindings).HasMaxLength(4000).IsRequired();
            builder.Property(x => x.Complications).HasMaxLength(1000);

            builder.HasOne(x => x.SurgeryBooking)
                .WithOne(b => b.IntraOpLog)
                .HasForeignKey<IntraOpLog>(x => x.SurgeryBookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ScrubNurse)
                .WithMany()
                .HasForeignKey(x => x.ScrubNurseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.CirculatingNurse)
                .WithMany()
                .HasForeignKey(x => x.CirculatingNurseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class PacuRecordConfiguration : IEntityTypeConfiguration<PacuRecord>
    {
        public void Configure(EntityTypeBuilder<PacuRecord> builder)
        {
            builder.ToTable("PacuRecords");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.NurseNotes).HasMaxLength(1000);

            builder.HasOne(x => x.SurgeryBooking)
                .WithOne(b => b.PacuRecord)
                .HasForeignKey<PacuRecord>(x => x.SurgeryBookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.PacuNurse)
                .WithMany()
                .HasForeignKey(x => x.PacuNurseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class OperativeReportConfiguration : IEntityTypeConfiguration<OperativeReport>
    {
        public void Configure(EntityTypeBuilder<OperativeReport> builder)
        {
            builder.ToTable("OperativeReports");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PreOpDiagnosis).HasMaxLength(500).IsRequired();
            builder.Property(x => x.PostOpDiagnosis).HasMaxLength(500).IsRequired();
            builder.Property(x => x.ProcedureDescription).HasMaxLength(4000).IsRequired();
            builder.Property(x => x.DvtProphylaxisOrders).HasMaxLength(1000);
            builder.Property(x => x.PostOpAnalgesiaOrders).HasMaxLength(1000);
            builder.Property(x => x.WoundCareOrders).HasMaxLength(1000);
            builder.Property(x => x.DietOrders).HasMaxLength(500);
            builder.Property(x => x.ActivityOrders).HasMaxLength(500);

            builder.HasOne(x => x.SurgeryBooking)
                .WithOne(b => b.OperativeReport)
                .HasForeignKey<OperativeReport>(x => x.SurgeryBookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ReportedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.ReportedByDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class SurgicalConsumableItemConfiguration : IEntityTypeConfiguration<SurgicalConsumableItem>
    {
        public void Configure(EntityTypeBuilder<SurgicalConsumableItem> builder)
        {
            builder.ToTable("SurgicalConsumableItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ItemName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.LotSerialNumber).HasMaxLength(100);
            builder.Property(x => x.Notes).HasMaxLength(500);
            builder.Property(x => x.UnitCostEGP).HasPrecision(18, 2);

            builder.HasOne(x => x.SurgeryBooking)
                .WithMany(b => b.Consumables)
                .HasForeignKey(x => x.SurgeryBookingId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

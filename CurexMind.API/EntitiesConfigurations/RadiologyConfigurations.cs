using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class RadiologyStudyConfiguration : IEntityTypeConfiguration<RadiologyStudy>
    {
        public void Configure(EntityTypeBuilder<RadiologyStudy> builder)
        {
            builder.ToTable("RadiologyStudies");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AccessionNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.StudyDescription).HasMaxLength(300).IsRequired();
            builder.Property(x => x.StudyInstanceUid).HasMaxLength(128);
            builder.Property(x => x.DicomViewerUrl).HasMaxLength(500);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DiagnosticOrder)
                .WithMany()
                .HasForeignKey(x => x.DiagnosticOrderId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Room)
                .WithMany()
                .HasForeignKey(x => x.RoomId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.PerformedByRadiographer)
                .WithMany()
                .HasForeignKey(x => x.PerformedByRadiographerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.AccessionNumber).IsUnique();
            builder.HasIndex(x => new { x.PatientId, x.Status });
            builder.HasIndex(x => new { x.ModalityType, x.ScheduledAt });
        }
    }

    public class RadiologyReportConfiguration : IEntityTypeConfiguration<RadiologyReport>
    {
        public void Configure(EntityTypeBuilder<RadiologyReport> builder)
        {
            builder.ToTable("RadiologyReports");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ClinicalIndication).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.Technique).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.ComparisonStudy).HasMaxLength(500);
            builder.Property(x => x.Findings).HasMaxLength(4000).IsRequired();
            builder.Property(x => x.Impression).HasMaxLength(4000).IsRequired();
            builder.Property(x => x.RadsScore).HasMaxLength(100);
            builder.Property(x => x.CriticalFindingDescription).HasMaxLength(1000);

            builder.HasOne(x => x.RadiologyStudy)
                .WithOne(s => s.Report)
                .HasForeignKey<RadiologyReport>(x => x.RadiologyStudyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ReportedByRadiologist)
                .WithMany()
                .HasForeignKey(x => x.ReportedByRadiologistId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class RadiologyReportAddendumConfiguration : IEntityTypeConfiguration<RadiologyReportAddendum>
    {
        public void Configure(EntityTypeBuilder<RadiologyReportAddendum> builder)
        {
            builder.ToTable("RadiologyReportAddenda");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AddendumText).HasMaxLength(4000).IsRequired();

            builder.HasOne(x => x.RadiologyReport)
                .WithMany(r => r.Addenda)
                .HasForeignKey(x => x.RadiologyReportId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.AuthoredByRadiologist)
                .WithMany()
                .HasForeignKey(x => x.AuthoredByRadiologistId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class RadiologyCriticalAlertConfiguration : IEntityTypeConfiguration<RadiologyCriticalAlert>
    {
        public void Configure(EntityTypeBuilder<RadiologyCriticalAlert> builder)
        {
            builder.ToTable("RadiologyCriticalAlerts");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CriticalFinding).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.AcknowledgeNotes).HasMaxLength(500);

            builder.HasOne(x => x.RadiologyStudy)
                .WithOne(s => s.CriticalAlert)
                .HasForeignKey<RadiologyCriticalAlert>(x => x.RadiologyStudyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.AcknowledgedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.AcknowledgedByDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class PatientRiskAlertConfiguration : IEntityTypeConfiguration<PatientRiskAlert>
    {
        public void Configure(EntityTypeBuilder<PatientRiskAlert> builder)
        {
            builder.ToTable("PatientRiskAlerts");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Description).HasMaxLength(500).IsRequired();
            builder.Property(x => x.ResolutionNotes).HasMaxLength(500);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.RecordedByStaff)
                .WithMany()
                .HasForeignKey(x => x.RecordedByStaffId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.ResolvedByStaff)
                .WithMany()
                .HasForeignKey(x => x.ResolvedByStaffId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.IsActive }).HasDatabaseName("IX_PatientRiskAlert_Patient_IsActive");
        }
    }

    public class MedicalRecordAuditLogConfiguration : IEntityTypeConfiguration<MedicalRecordAuditLog>
    {
        public void Configure(EntityTypeBuilder<MedicalRecordAuditLog> builder)
        {
            builder.ToTable("MedicalRecordAuditLogs");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Action).HasMaxLength(100).IsRequired();
            builder.Property(x => x.ResourceName).HasMaxLength(100).HasDefaultValue("UnifiedEHR");
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.Property(x => x.IpAddress).HasMaxLength(50);
            builder.Property(x => x.UserAgent).HasMaxLength(500);
            builder.Property(x => x.AccessReason).HasMaxLength(500);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.AccessedByUser)
                .WithMany()
                .HasForeignKey(x => x.AccessedByUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.AccessedAt }).HasDatabaseName("IX_MedicalRecordAuditLog_Patient_AccessedAt");
            builder.HasIndex(x => x.CorrelationId).HasDatabaseName("IX_MedicalRecordAuditLog_CorrelationId");
        }
    }
}

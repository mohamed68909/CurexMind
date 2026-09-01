using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class ClinicalProblemConfiguration : IEntityTypeConfiguration<ClinicalProblem>
    {
        public void Configure(EntityTypeBuilder<ClinicalProblem> builder)
        {
            builder.ToTable("ClinicalProblems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Icd10Code).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(300).IsRequired();
            builder.Property(x => x.ClinicalNotes).HasMaxLength(2000);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DiagnosingDoctor)
                .WithMany()
                .HasForeignKey(x => x.DiagnosingDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.Status });
            builder.HasIndex(x => x.Icd10Code);
        }
    }

    public class PatientCdssAlertConfiguration : IEntityTypeConfiguration<PatientCdssAlert>
    {
        public void Configure(EntityTypeBuilder<PatientCdssAlert> builder)
        {
            builder.ToTable("PatientCdssAlerts");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AlertMessage).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.ClinicalRecommendation).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.OverrideReason).HasMaxLength(1000);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AcknowledgedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.AcknowledgedByDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.IsAcknowledged });
            builder.HasIndex(x => new { x.RuleType, x.Severity });
        }
    }

    public class ChronicCarePlanConfiguration : IEntityTypeConfiguration<ChronicCarePlan>
    {
        public void Configure(EntityTypeBuilder<ChronicCarePlan> builder)
        {
            builder.ToTable("ChronicCarePlans");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TargetBiometricGoals).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.ActionPlanNotes).HasMaxLength(2000);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PrimaryDoctor)
                .WithMany()
                .HasForeignKey(x => x.PrimaryDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.Condition });
        }
    }

    public class ClinicalHandoverSbarConfiguration : IEntityTypeConfiguration<ClinicalHandoverSbar>
    {
        public void Configure(EntityTypeBuilder<ClinicalHandoverSbar> builder)
        {
            builder.ToTable("ClinicalHandoverSbars");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Situation).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.Background).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.Assessment).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.Recommendation).HasMaxLength(2000).IsRequired();

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReportingStaffUser)
                .WithMany()
                .HasForeignKey(x => x.ReportingStaffUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.ReceivingStaffUser)
                .WithMany()
                .HasForeignKey(x => x.ReceivingStaffUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.HandoverTime });
        }
    }
}

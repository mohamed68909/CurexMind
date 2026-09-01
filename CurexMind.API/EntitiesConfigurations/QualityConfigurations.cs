using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class PatientSafetyIncidentConfiguration : IEntityTypeConfiguration<PatientSafetyIncident>
    {
        public void Configure(EntityTypeBuilder<PatientSafetyIncident> builder)
        {
            builder.ToTable("PatientSafetyIncidents");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.IncidentNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Location).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(4000).IsRequired();
            builder.Property(x => x.ImmediateActionTaken).HasMaxLength(2000).IsRequired();

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.ReportedByStaffUser)
                .WithMany()
                .HasForeignKey(x => x.ReportedByStaffUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.IncidentNumber).IsUnique();
            builder.HasIndex(x => new { x.Category, x.Severity });
            builder.HasIndex(x => x.Status);
        }
    }

    public class IncidentRootCauseAnalysisConfiguration : IEntityTypeConfiguration<IncidentRootCauseAnalysis>
    {
        public void Configure(EntityTypeBuilder<IncidentRootCauseAnalysis> builder)
        {
            builder.ToTable("IncidentRootCauseAnalyses");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Methodology).HasMaxLength(100).IsRequired();
            builder.Property(x => x.PrimaryRootCause).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.ContributingFactors).HasMaxLength(2000).IsRequired();

            builder.HasOne(x => x.Incident)
                .WithMany(i => i.RootCauseAnalyses)
                .HasForeignKey(x => x.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.InvestigatedByStaffUser)
                .WithMany()
                .HasForeignKey(x => x.InvestigatedByStaffUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class CorrectivePreventiveActionConfiguration : IEntityTypeConfiguration<CorrectivePreventiveAction>
    {
        public void Configure(EntityTypeBuilder<CorrectivePreventiveAction> builder)
        {
            builder.ToTable("CorrectivePreventiveActions");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ActionDescription).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.ResponsiblePersonName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.VerificationNotes).HasMaxLength(1000);

            builder.HasOne(x => x.Incident)
                .WithMany(i => i.CapaActions)
                .HasForeignKey(x => x.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.IsImplemented);
        }
    }

    public class HaiSurveillanceRecordConfiguration : IEntityTypeConfiguration<HaiSurveillanceRecord>
    {
        public void Configure(EntityTypeBuilder<HaiSurveillanceRecord> builder)
        {
            builder.ToTable("HaiSurveillanceRecords");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PathogenIdentified).HasMaxLength(200).IsRequired();
            builder.Property(x => x.AntibiogramSensitivity).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.DepartmentWard).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(1000);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.InfectionControlNurse)
                .WithMany()
                .HasForeignKey(x => x.InfectionControlNurseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.InfectionType });
        }
    }

    public class AspDrugPreAuthConfiguration : IEntityTypeConfiguration<AspDrugPreAuth>
    {
        public void Configure(EntityTypeBuilder<AspDrugPreAuth> builder)
        {
            builder.ToTable("AspDrugPreAuths");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.RestrictedDrugName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.ClinicalIndication).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.MicrobiologyCultureResult).HasMaxLength(1000);
            builder.Property(x => x.ReviewNotes).HasMaxLength(1000);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.RequestedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.RequestedByDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.ReviewedBySpecialist)
                .WithMany()
                .HasForeignKey(x => x.ReviewedBySpecialistId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.Status });
        }
    }

    public class QualityAuditRecordConfiguration : IEntityTypeConfiguration<QualityAuditRecord>
    {
        public void Configure(EntityTypeBuilder<QualityAuditRecord> builder)
        {
            builder.ToTable("QualityAuditRecords");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.DepartmentLocation).HasMaxLength(100).IsRequired();
            builder.Property(x => x.FindingsAndRecommendations).HasMaxLength(3000).IsRequired();
            builder.Property(x => x.CompliancePercentage).HasPrecision(5, 2);

            builder.HasOne(x => x.AuditorStaffUser)
                .WithMany()
                .HasForeignKey(x => x.AuditorStaffUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.AuditType, x.AuditDate });
        }
    }
}

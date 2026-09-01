using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class PatientDuplicateMatchConfiguration : IEntityTypeConfiguration<PatientDuplicateMatch>
    {
        public void Configure(EntityTypeBuilder<PatientDuplicateMatch> builder)
        {
            builder.ToTable("PatientDuplicateMatches");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MatchReasons).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.MatchScore).HasPrecision(5, 2);

            builder.HasOne(x => x.PrimaryPatient)
                .WithMany()
                .HasForeignKey(x => x.PrimaryPatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CandidatePatient)
                .WithMany()
                .HasForeignKey(x => x.CandidatePatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ResolvedByStaffUser)
                .WithMany()
                .HasForeignKey(x => x.ResolvedByStaffUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PrimaryPatientId, x.CandidatePatientId }).IsUnique();
            builder.HasIndex(x => x.Status);
        }
    }

    public class PatientMergeAuditConfiguration : IEntityTypeConfiguration<PatientMergeAudit>
    {
        public void Configure(EntityTypeBuilder<PatientMergeAudit> builder)
        {
            builder.ToTable("PatientMergeAudits");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MergedEntitiesSummary).HasMaxLength(4000).IsRequired();

            builder.HasOne(x => x.TargetPatient)
                .WithMany()
                .HasForeignKey(x => x.TargetPatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.MergedByStaffUser)
                .WithMany()
                .HasForeignKey(x => x.MergedByStaffUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.SourcePatientId);
            builder.HasIndex(x => x.TargetPatientId);
        }
    }

    public class PatientProxyAccessConfiguration : IEntityTypeConfiguration<PatientProxyAccess>
    {
        public void Configure(EntityTypeBuilder<PatientProxyAccess> builder)
        {
            builder.ToTable("PatientProxyAccesses");
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ProxyUser)
                .WithMany()
                .HasForeignKey(x => x.ProxyUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.PatientId, x.ProxyUserId, x.Status });
        }
    }

    public class PortalSecureMessageConfiguration : IEntityTypeConfiguration<PortalSecureMessage>
    {
        public void Configure(EntityTypeBuilder<PortalSecureMessage> builder)
        {
            builder.ToTable("PortalSecureMessages");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Subject).HasMaxLength(200).IsRequired();
            builder.Property(x => x.MessageBody).HasMaxLength(4000).IsRequired();

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Doctor)
                .WithMany()
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SenderUser)
                .WithMany()
                .HasForeignKey(x => x.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.PatientId, x.DoctorId });
            builder.HasIndex(x => x.IsRead);
        }
    }
}

using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class ClinicalTrialProtocolConfiguration : IEntityTypeConfiguration<ClinicalTrialProtocol>
    {
        public void Configure(EntityTypeBuilder<ClinicalTrialProtocol> builder)
        {
            builder.ToTable("ClinicalTrialProtocols");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ProtocolCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Title).HasMaxLength(250).IsRequired();
            builder.Property(x => x.EligibilityCriteriaJson).HasMaxLength(4000);

            builder.HasOne(x => x.PrincipalInvestigatorDoctor)
                .WithMany()
                .HasForeignKey(x => x.PrincipalInvestigatorDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ProtocolCode).IsUnique();
            builder.HasIndex(x => x.Status);
        }
    }

    public class TrialStudyArmConfiguration : IEntityTypeConfiguration<TrialStudyArm>
    {
        public void Configure(EntityTypeBuilder<TrialStudyArm> builder)
        {
            builder.ToTable("TrialStudyArms");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ArmName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.TreatmentIntervention).HasMaxLength(500);

            builder.HasOne(x => x.TrialProtocol)
                .WithMany(p => p.StudyArms)
                .HasForeignKey(x => x.TrialProtocolId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class TrialSubjectEnrollmentConfiguration : IEntityTypeConfiguration<TrialSubjectEnrollment>
    {
        public void Configure(EntityTypeBuilder<TrialSubjectEnrollment> builder)
        {
            builder.ToTable("TrialSubjectEnrollments");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SubjectCode).HasMaxLength(50).IsRequired();

            builder.HasOne(x => x.TrialProtocol)
                .WithMany(p => p.Subjects)
                .HasForeignKey(x => x.TrialProtocolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.StudyArm)
                .WithMany()
                .HasForeignKey(x => x.StudyArmId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.TrialProtocolId, x.PatientId }).IsUnique();
            builder.HasIndex(x => x.SubjectCode).IsUnique();
        }
    }

    public class TrialAdverseEventConfiguration : IEntityTypeConfiguration<TrialAdverseEvent>
    {
        public void Configure(EntityTypeBuilder<TrialAdverseEvent> builder)
        {
            builder.ToTable("TrialAdverseEvents");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.EventDescription).HasMaxLength(2000).IsRequired();

            builder.HasOne(x => x.TrialProtocol)
                .WithMany(p => p.AdverseEvents)
                .HasForeignKey(x => x.TrialProtocolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TrialSubject)
                .WithMany()
                .HasForeignKey(x => x.TrialSubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReportedByStaffUser)
                .WithMany()
                .HasForeignKey(x => x.ReportedByStaffUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.IsSeriousAdverseEvent);
        }
    }

    public class BioSpecimenSampleConfiguration : IEntityTypeConfiguration<BioSpecimenSample>
    {
        public void Configure(EntityTypeBuilder<BioSpecimenSample> builder)
        {
            builder.ToTable("BioSpecimenSamples");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SpecimenBarcode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.FreezerIdentifier).HasMaxLength(50).IsRequired();
            builder.Property(x => x.RackNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.BoxNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.GridCoordinate).HasMaxLength(20).IsRequired();
            builder.Property(x => x.VolumeMl).HasPrecision(8, 3);
            builder.Property(x => x.StorageTemperatureCelsius).HasPrecision(5, 2);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TrialSubject)
                .WithMany()
                .HasForeignKey(x => x.TrialSubjectId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.CheckedOutByUser)
                .WithMany()
                .HasForeignKey(x => x.CheckedOutByUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.SpecimenBarcode).IsUnique();
            builder.HasIndex(x => x.Status);
        }
    }
}

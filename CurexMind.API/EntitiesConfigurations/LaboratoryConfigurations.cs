using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class LabSpecimenConfiguration : IEntityTypeConfiguration<LabSpecimen>
    {
        public void Configure(EntityTypeBuilder<LabSpecimen> builder)
        {
            builder.ToTable("LabSpecimens");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AccessionNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.CollectionTube).HasMaxLength(100).IsRequired();
            builder.Property(x => x.RejectionNotes).HasMaxLength(500);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DiagnosticOrder)
                .WithMany()
                .HasForeignKey(x => x.DiagnosticOrderId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.CollectedByStaff)
                .WithMany()
                .HasForeignKey(x => x.CollectedByStaffId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.ReceivedByStaff)
                .WithMany()
                .HasForeignKey(x => x.ReceivedByStaffId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.AccessionNumber).IsUnique();
            builder.HasIndex(x => new { x.PatientId, x.Status });
        }
    }

    public class LabTestParameterResultConfiguration : IEntityTypeConfiguration<LabTestParameterResult>
    {
        public void Configure(EntityTypeBuilder<LabTestParameterResult> builder)
        {
            builder.ToTable("LabTestParameterResults");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ParameterCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ParameterName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.TextValue).HasMaxLength(500);
            builder.Property(x => x.Unit).HasMaxLength(50);
            builder.Property(x => x.NumericValue).HasPrecision(18, 4);
            builder.Property(x => x.ReferenceRangeLow).HasPrecision(18, 4);
            builder.Property(x => x.ReferenceRangeHigh).HasPrecision(18, 4);
            builder.Property(x => x.CriticalLow).HasPrecision(18, 4);
            builder.Property(x => x.CriticalHigh).HasPrecision(18, 4);
            builder.Property(x => x.PreviousValue).HasPrecision(18, 4);

            builder.HasOne(x => x.LabSpecimen)
                .WithMany(s => s.Results)
                .HasForeignKey(x => x.LabSpecimenId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.DiagnosticOrderItem)
                .WithMany()
                .HasForeignKey(x => x.DiagnosticOrderItemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.PerformedByTech)
                .WithMany()
                .HasForeignKey(x => x.PerformedByTechId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.LabSpecimenId, x.ParameterCode });
        }
    }

    public class LabVerificationReportConfiguration : IEntityTypeConfiguration<LabVerificationReport>
    {
        public void Configure(EntityTypeBuilder<LabVerificationReport> builder)
        {
            builder.ToTable("LabVerificationReports");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PathologistComments).HasMaxLength(2000);
            builder.Property(x => x.PanicAcknowledgeNotes).HasMaxLength(500);

            builder.HasOne(x => x.LabSpecimen)
                .WithOne(s => s.VerificationReport)
                .HasForeignKey<LabVerificationReport>(x => x.LabSpecimenId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.VerifiedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.VerifiedByDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.PanicAcknowledgedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.PanicAcknowledgedByDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

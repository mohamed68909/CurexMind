using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class ClinicalOrderSetConfiguration : IEntityTypeConfiguration<ClinicalOrderSet>
    {
        public void Configure(EntityTypeBuilder<ClinicalOrderSet> builder)
        {
            builder.ToTable("ClinicalOrderSets");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Specialty).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.DiagnosisIcd10Code).HasMaxLength(20);
            builder.Property(x => x.DiagnosisName).HasMaxLength(300);

            builder.HasOne(x => x.CreatedByDoctor)
                .WithMany()
                .HasForeignKey(x => x.CreatedByDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(x => x.Items)
                .WithOne(i => i.OrderSet)
                .HasForeignKey(i => i.OrderSetId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.Specialty, x.IsActive }).HasDatabaseName("IX_ClinicalOrderSet_Specialty_Active");
            builder.HasIndex(x => x.CreatedByDoctorId).HasDatabaseName("IX_ClinicalOrderSet_Doctor");
        }
    }

    public class ClinicalOrderSetItemConfiguration : IEntityTypeConfiguration<ClinicalOrderSetItem>
    {
        public void Configure(EntityTypeBuilder<ClinicalOrderSetItem> builder)
        {
            builder.ToTable("ClinicalOrderSetItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MedicationName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Strength).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Frequency).HasMaxLength(100).IsRequired();
            builder.Property(x => x.InstructionsArabic).HasMaxLength(500);
            builder.Property(x => x.InstructionsEnglish).HasMaxLength(500);
            builder.Property(x => x.ClinicalNotes).HasMaxLength(500);
        }
    }
}

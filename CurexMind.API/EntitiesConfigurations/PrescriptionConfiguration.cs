using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
    {
        public void Configure(EntityTypeBuilder<Prescription> builder)
        {
            builder.ToTable("Prescriptions");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PrescriptionNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(1000);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Doctor)
                .WithMany()
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Items)
                .WithOne(x => x.Prescription)
                .HasForeignKey(x => x.PrescriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.PrescriptionNumber).IsUnique().HasDatabaseName("IX_Prescription_Number");
            builder.HasIndex(x => new { x.PatientId, x.IssueDate }).HasDatabaseName("IX_Prescription_Patient_Date");
        }
    }

    public class PrescriptionItemConfiguration : IEntityTypeConfiguration<PrescriptionItem>
    {
        public void Configure(EntityTypeBuilder<PrescriptionItem> builder)
        {
            builder.ToTable("PrescriptionItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MedicationName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Strength).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Frequency).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Instructions).HasMaxLength(500);
            builder.Property(x => x.AllergyWarning).HasMaxLength(500);
        }
    }
}

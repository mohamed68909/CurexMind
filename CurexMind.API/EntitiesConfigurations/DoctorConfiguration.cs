using CurexMind.API.Entities;
using CurexMind.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntityConfiguration
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(d => d.Specialization)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(d => d.SubSpecialty)
                .HasMaxLength(200);

            builder.Property(d => d.LicenseNumber)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(d => d.Qualifications)
                .HasMaxLength(500);

            builder.Property(d => d.Certifications)
                .HasMaxLength(500);

            builder.Property(d => d.YearsOfExperience)
                .IsRequired();

            builder.Property(d => d.ConsultationDurationMinutes)
                .HasDefaultValue(30);

            builder.Property(d => d.Languages)
                .HasMaxLength(200);

            builder.Property(d => d.Price)
                .HasPrecision(18, 2);

            builder.HasOne(d => d.User)
                .WithOne(u => u.Doctor)
                .HasForeignKey<Doctor>(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(d => d.Clinic)
                .WithMany(c => c.Doctors)
                .HasForeignKey(d => d.ClinicId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(d => d.LicenseNumber)
                .IsUnique()
                .HasDatabaseName("IX_DoctorLicenseNumber");

            builder.HasData(
                new Doctor
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    FullName = "Dr. John Smith",
                    Specialization = "Cardiology",
                    SubSpecialty = "Interventional Cardiology",
                    LicenseNumber = "DOC-LIC-2025-001",
                    Qualifications = "MD in Cardiology, Cairo University",
                    Certifications = "Board Certified Cardiologist (FACC)",
                    Gender = Gender.Male,
                    YearsOfExperience = 12,
                    ConsultationDurationMinutes = 30,
                    ClinicId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    UserId = "4E14506C-D3C0-4AE3-8616-5EB95A764358",
                    Languages = "English, Spanish",
                    CreatedById = "system"
                }
            );
        }
    }
}

using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            var encryptedConverter = new CurexMind.API.Helpers.EncryptedStringConverter();

            builder.HasKey(n => n.PatientId);

            builder.Property(n => n.MedicalRecordNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(n => n.NationalId)
                .HasMaxLength(500)
                .HasConversion(encryptedConverter);

            builder.Property(n => n.PassportNumber)
                .HasMaxLength(500)
                .HasConversion(encryptedConverter);

            builder.Property(u => u.Occupation)
                .HasMaxLength(100);

            builder.Property(u => u.Address)
                .HasMaxLength(1000)
                .HasConversion(encryptedConverter);

            builder.Property(u => u.City)
                .HasMaxLength(100);

            builder.Property(u => u.Governorate)
                .HasMaxLength(100);

            builder.Property(u => u.Notes)
                .HasMaxLength(2000)
                .HasConversion(encryptedConverter);

            builder.HasOne(n => n.User)
                .WithOne(u => u.Patient)
                .HasForeignKey<Patient>(n => n.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(n => n.MedicalRecordNumber)
                .IsUnique()
                .HasDatabaseName("IX_Patient_MRN");

            builder.HasIndex(n => n.NationalId)
                .IsUnique()
                .HasFilter("[NationalId] IS NOT NULL")
                .HasDatabaseName("IX_Patient_NationalId");

            builder.HasIndex(n => n.PassportNumber)
                .IsUnique()
                .HasFilter("[PassportNumber] IS NOT NULL")
                .HasDatabaseName("IX_Patient_PassportNumber");

            builder.HasMany(p => p.EmergencyContacts)
                .WithOne(e => e.Patient)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Allergies)
                .WithOne(a => a.Patient)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Conditions)
                .WithOne(c => c.Patient)
                .HasForeignKey(c => c.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.VitalSignsRecords)
                .WithOne(v => v.Patient)
                .HasForeignKey(v => v.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Documents)
                .WithOne(d => d.Patient)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Patient
                {
                    PatientId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    MedicalRecordNumber = "MRN-202509-00001",
                    NationalId = "29812345678901",
                    Gender = Gender.Male,
                    BloodType = BloodType.O_Positive,
                    SocialStatus = SocialStatus.Single,
                    DateOfBirth = new DateTime(1998, 5, 20, 0, 0, 0, DateTimeKind.Utc),
                    Address = "15 Tahrir Square, Cairo",
                    City = "Cairo",
                    Governorate = "Cairo",
                    Notes = "First patient note",
                    UserId = DefaultUsers.PatientUser.Id,
                    CreatedOn = new DateTime(2025, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedOn = new DateTime(2025, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    CreatedById = "system"
                }
            );
        }
    }
}

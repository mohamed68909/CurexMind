using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class EmergencyContactConfiguration : IEntityTypeConfiguration<EmergencyContact>
    {
        public void Configure(EntityTypeBuilder<EmergencyContact> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(e => e.PhoneNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.AlternativePhoneNumber)
                .HasMaxLength(50);

            builder.Property(e => e.Notes)
                .HasMaxLength(500);

            builder.HasIndex(e => e.PatientId)
                .HasDatabaseName("IX_EmergencyContact_PatientId");
        }
    }
}

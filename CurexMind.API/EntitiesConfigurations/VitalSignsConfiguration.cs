using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class VitalSignsConfiguration : IEntityTypeConfiguration<VitalSigns>
    {
        public void Configure(EntityTypeBuilder<VitalSigns> builder)
        {
            builder.HasKey(v => v.Id);

            builder.Property(v => v.TemperatureCelsius)
                .HasPrecision(4, 1);

            builder.Property(v => v.OxygenSaturation)
                .HasPrecision(5, 2);

            builder.Property(v => v.HeightCm)
                .HasPrecision(5, 2);

            builder.Property(v => v.WeightKg)
                .HasPrecision(5, 2);

            builder.Property(v => v.BloodGlucoseMgDl)
                .HasPrecision(6, 2);

            builder.Property(v => v.Notes)
                .HasMaxLength(500);

            builder.HasIndex(v => v.PatientId)
                .HasDatabaseName("IX_VitalSigns_PatientId");

            builder.HasIndex(v => v.RecordedAt)
                .HasDatabaseName("IX_VitalSigns_RecordedAt");
        }
    }
}

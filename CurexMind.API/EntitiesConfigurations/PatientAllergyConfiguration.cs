using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class PatientAllergyConfiguration : IEntityTypeConfiguration<PatientAllergy>
    {
        public void Configure(EntityTypeBuilder<PatientAllergy> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Allergen)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(a => a.Reaction)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(a => a.Notes)
                .HasMaxLength(500);

            builder.HasIndex(a => a.PatientId)
                .HasDatabaseName("IX_PatientAllergy_PatientId");
        }
    }
}

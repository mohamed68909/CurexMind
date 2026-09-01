using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class PatientConditionConfiguration : IEntityTypeConfiguration<PatientCondition>
    {
        public void Configure(EntityTypeBuilder<PatientCondition> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.ConditionName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.ICD10Code)
                .HasMaxLength(20);

            builder.Property(c => c.Notes)
                .HasMaxLength(500);

            builder.HasIndex(c => c.PatientId)
                .HasDatabaseName("IX_PatientCondition_PatientId");
        }
    }
}

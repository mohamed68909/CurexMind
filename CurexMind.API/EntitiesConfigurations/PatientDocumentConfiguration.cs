using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class PatientDocumentConfiguration : IEntityTypeConfiguration<PatientDocument>
    {
        public void Configure(EntityTypeBuilder<PatientDocument> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(d => d.FileName)
                .IsRequired()
                .HasMaxLength(260);

            builder.Property(d => d.StoredFileName)
                .IsRequired()
                .HasMaxLength(260);

            builder.Property(d => d.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(d => d.StoragePath)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(d => d.Notes)
                .HasMaxLength(500);

            builder.HasIndex(d => d.PatientId)
                .HasDatabaseName("IX_PatientDocument_PatientId");

            builder.HasIndex(d => d.Category)
                .HasDatabaseName("IX_PatientDocument_Category");
        }
    }
}

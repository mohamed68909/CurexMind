using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class DiagnosticOrderConfiguration : IEntityTypeConfiguration<DiagnosticOrder>
    {
        public void Configure(EntityTypeBuilder<DiagnosticOrder> builder)
        {
            builder.ToTable("DiagnosticOrders");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.OrderNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ClinicalIndication).HasMaxLength(1000).IsRequired();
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
                .WithOne(x => x.DiagnosticOrder)
                .HasForeignKey(x => x.DiagnosticOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.OrderNumber).IsUnique().HasDatabaseName("IX_DiagnosticOrder_Number");
            builder.HasIndex(x => new { x.PatientId, x.OrderedDate }).HasDatabaseName("IX_DiagnosticOrder_Patient_Date");
        }
    }

    public class DiagnosticOrderItemConfiguration : IEntityTypeConfiguration<DiagnosticOrderItem>
    {
        public void Configure(EntityTypeBuilder<DiagnosticOrderItem> builder)
        {
            builder.ToTable("DiagnosticOrderItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TestCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.TestName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.ResultSummary).HasMaxLength(4000);
            builder.Property(x => x.Notes).HasMaxLength(1000);
        }
    }
}

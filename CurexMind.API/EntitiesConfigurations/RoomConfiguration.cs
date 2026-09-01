using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.RoomNumber)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(r => r.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(r => r.Notes)
                   .HasMaxLength(500);

            builder.Property(r => r.IsActive)
                   .IsRequired();

            builder.HasOne(r => r.Clinic)
                   .WithMany(c => c.Rooms)
                   .HasForeignKey(r => r.ClinicId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(r => new { r.ClinicId, r.RoomNumber })
                   .IsUnique()
                   .HasDatabaseName("IX_Clinic_RoomNumber");
        }
    }
}

using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.ToTable("DoctorSchedules");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SlotDurationMinutes).HasDefaultValue(15);
            builder.Property(x => x.MaxPatientsPerDay).HasDefaultValue(30);
            builder.Property(x => x.Notes).HasMaxLength(500);

            builder.HasOne(x => x.Doctor)
                .WithMany()
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Clinic)
                .WithMany()
                .HasForeignKey(x => x.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.DoctorId, x.ClinicId, x.DayOfWeek }).HasDatabaseName("IX_DoctorSchedule_Lookup");
        }
    }

    public class DoctorLeaveConfiguration : IEntityTypeConfiguration<DoctorLeave>
    {
        public void Configure(EntityTypeBuilder<DoctorLeave> builder)
        {
            builder.ToTable("DoctorLeaves");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Reason).HasMaxLength(300).IsRequired();

            builder.HasOne(x => x.Doctor)
                .WithMany()
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.DoctorId, x.StartDate, x.EndDate }).HasDatabaseName("IX_DoctorLeave_Dates");
        }
    }
}

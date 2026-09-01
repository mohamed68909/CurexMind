using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class PatientQueueEntryConfiguration : IEntityTypeConfiguration<PatientQueueEntry>
    {
        public void Configure(EntityTypeBuilder<PatientQueueEntry> builder)
        {
            builder.ToTable("PatientQueueEntries");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Notes).HasMaxLength(500);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Doctor)
                .WithMany()
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Clinic)
                .WithMany()
                .HasForeignKey(x => x.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Appointment)
                .WithMany()
                .HasForeignKey(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.DoctorId, x.QueueDate, x.Status }).HasDatabaseName("IX_PatientQueue_Doctor_Date_Status");
            builder.HasIndex(x => new { x.ClinicId, x.QueueDate }).HasDatabaseName("IX_PatientQueue_Clinic_Date");
        }
    }
}

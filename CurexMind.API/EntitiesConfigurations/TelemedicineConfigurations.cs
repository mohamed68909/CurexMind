using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class TelemedicineSessionConfiguration : IEntityTypeConfiguration<TelemedicineSession>
    {
        public void Configure(EntityTypeBuilder<TelemedicineSession> builder)
        {
            builder.ToTable("TelemedicineSessions");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SessionCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.RoomUrl).HasMaxLength(500).IsRequired();
            builder.Property(x => x.MeetingToken).HasMaxLength(500).IsRequired();
            builder.Property(x => x.DoctorConsultationNotes).HasMaxLength(4000);

            builder.HasOne(x => x.Appointment)
                .WithMany()
                .HasForeignKey(x => x.AppointmentId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Doctor)
                .WithMany()
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Prescription)
                .WithMany()
                .HasForeignKey(x => x.PrescriptionId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.SessionCode).IsUnique();
            builder.HasIndex(x => new { x.DoctorId, x.ScheduledStartTime });
            builder.HasIndex(x => new { x.PatientId, x.Status });
        }
    }

    public class RpmTelemetryReadingConfiguration : IEntityTypeConfiguration<RpmTelemetryReading>
    {
        public void Configure(EntityTypeBuilder<RpmTelemetryReading> builder)
        {
            builder.ToTable("RpmTelemetryReadings");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.DeviceSerialNumber).HasMaxLength(100).IsRequired();
            builder.Property(x => x.UnitOfMeasure).HasMaxLength(50).IsRequired();
            builder.Property(x => x.AlertMessage).HasMaxLength(1000);

            builder.Property(x => x.PrimaryValue).HasPrecision(10, 2);
            builder.Property(x => x.SecondaryValue).HasPrecision(10, 2);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AcknowledgedByStaffUser)
                .WithMany()
                .HasForeignKey(x => x.AcknowledgedByStaffUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.RecordedAt });
            builder.HasIndex(x => new { x.AlertSeverity, x.IsAcknowledgedByClinician });
        }
    }
}

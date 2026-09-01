using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class QueueTokenConfiguration : IEntityTypeConfiguration<QueueToken>
    {
        public void Configure(EntityTypeBuilder<QueueToken> builder)
        {
            builder.ToTable("QueueTokens");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TokenNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Barcode).HasMaxLength(100);
            builder.Property(x => x.PrintableSlipText).HasMaxLength(4000);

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

            builder.HasOne(x => x.QueueEntry)
                .WithMany()
                .HasForeignKey(x => x.QueueEntryId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.ClinicId, x.IssuedAt }).HasDatabaseName("IX_QueueToken_Clinic_IssuedAt");
        }
    }

    public class CashDrawerShiftConfiguration : IEntityTypeConfiguration<CashDrawerShift>
    {
        public void Configure(EntityTypeBuilder<CashDrawerShift> builder)
        {
            builder.ToTable("CashDrawerShifts");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Notes).HasMaxLength(1000);

            builder.HasOne(x => x.ReceptionistUser)
                .WithMany()
                .HasForeignKey(x => x.ReceptionistUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.ReceptionistUserId, x.Status }).HasDatabaseName("IX_CashDrawerShift_User_Status");
        }
    }
}

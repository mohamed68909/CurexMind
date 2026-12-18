using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class ClinicalEncounterConfiguration : IEntityTypeConfiguration<ClinicalEncounter>
    {
        public void Configure(EntityTypeBuilder<ClinicalEncounter> builder)
        {
            var encryptedConverter = new CurexMind.API.Helpers.EncryptedStringConverter();

            builder.ToTable("ClinicalEncounters");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ChiefComplaint).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.HistoryOfPresentIllness).HasMaxLength(4000);
            builder.Property(x => x.PhysicalExamination).HasMaxLength(4000);
            builder.Property(x => x.DiagnosisNotes).HasMaxLength(4000).HasConversion(encryptedConverter);
            builder.Property(x => x.PrimaryDiagnosisCode).HasMaxLength(20);
            builder.Property(x => x.PrimaryDiagnosisName).HasMaxLength(300);
            builder.Property(x => x.FollowUpInstructions).HasMaxLength(1000);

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

            builder.HasOne(x => x.SignedOffByDoctor)
                .WithMany()
                .HasForeignKey(x => x.SignedOffByDoctorId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.SoapNote)
                .WithOne(x => x.Encounter)
                .HasForeignKey<EncounterSoapNote>(x => x.EncounterId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Addendums)
                .WithOne(x => x.Encounter)
                .HasForeignKey(x => x.EncounterId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Prescriptions)
                .WithOne(x => x.Encounter)
                .HasForeignKey(x => x.EncounterId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(x => x.DiagnosticOrders)
                .WithOne(x => x.Encounter)
                .HasForeignKey(x => x.EncounterId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.EncounterDate }).HasDatabaseName("IX_ClinicalEncounter_Patient_Date");
            builder.HasIndex(x => new { x.DoctorId, x.EncounterDate }).HasDatabaseName("IX_ClinicalEncounter_Doctor_Date");
        }
    }

    public class EncounterSoapNoteConfiguration : IEntityTypeConfiguration<EncounterSoapNote>
    {
        public void Configure(EntityTypeBuilder<EncounterSoapNote> builder)
        {
            builder.ToTable("EncounterSoapNotes");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Subjective).HasMaxLength(4000);
            builder.Property(x => x.Objective).HasMaxLength(4000);
            builder.Property(x => x.Assessment).HasMaxLength(4000);
            builder.Property(x => x.Plan).HasMaxLength(4000);
        }
    }

    public class EncounterAddendumConfiguration : IEntityTypeConfiguration<EncounterAddendum>
    {
        public void Configure(EntityTypeBuilder<EncounterAddendum> builder)
        {
            builder.ToTable("EncounterAddendums");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Note).HasMaxLength(2000).IsRequired();

            builder.HasOne(x => x.DoctorUser)
                .WithMany()
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

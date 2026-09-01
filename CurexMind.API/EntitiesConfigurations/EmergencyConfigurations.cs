using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class EmergencyVisitConfiguration : IEntityTypeConfiguration<EmergencyVisit>
    {
        public void Configure(EntityTypeBuilder<EmergencyVisit> builder)
        {
            builder.ToTable("EmergencyVisits");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.EmergencyAccessionNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.TraumaAlias).HasMaxLength(100);
            builder.Property(x => x.ChiefComplaint).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.ArrivalMode).HasMaxLength(100).IsRequired();
            builder.Property(x => x.AssignedBayName).HasMaxLength(100);
            builder.Property(x => x.DispositionNotes).HasMaxLength(2000);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.AssignedDoctor)
                .WithMany()
                .HasForeignKey(x => x.AssignedDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.AssignedNurseUser)
                .WithMany()
                .HasForeignKey(x => x.AssignedNurseUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.EmergencyAccessionNumber).IsUnique();
            builder.HasIndex(x => new { x.Status, x.ArrivalTime });
            builder.HasIndex(x => new { x.CurrentEsiLevel, x.Status });
        }
    }

    public class EmergencyTriageAssessmentConfiguration : IEntityTypeConfiguration<EmergencyTriageAssessment>
    {
        public void Configure(EntityTypeBuilder<EmergencyTriageAssessment> builder)
        {
            builder.ToTable("EmergencyTriageAssessments");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TriageNotes).HasMaxLength(2000);

            builder.HasOne(x => x.EmergencyVisit)
                .WithMany(v => v.TriageAssessments)
                .HasForeignKey(x => x.EmergencyVisitId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.TriageNurseUser)
                .WithMany()
                .HasForeignKey(x => x.TriageNurseUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.EmergencyVisitId, x.AssessedAt });
        }
    }

    public class EmergencyStatOrderConfiguration : IEntityTypeConfiguration<EmergencyStatOrder>
    {
        public void Configure(EntityTypeBuilder<EmergencyStatOrder> builder)
        {
            builder.ToTable("EmergencyStatOrders");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.ExecutionNotes).HasMaxLength(1000);

            builder.HasOne(x => x.EmergencyVisit)
                .WithMany(v => v.StatOrders)
                .HasForeignKey(x => x.EmergencyVisitId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Doctor)
                .WithMany()
                .HasForeignKey(x => x.DoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.ExecutedByNurseUser)
                .WithMany()
                .HasForeignKey(x => x.ExecutedByNurseUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.EmergencyVisitId, x.IsExecuted });
        }
    }

    public class EmergencyCodeActivationConfiguration : IEntityTypeConfiguration<EmergencyCodeActivation>
    {
        public void Configure(EntityTypeBuilder<EmergencyCodeActivation> builder)
        {
            builder.ToTable("EmergencyCodeActivations");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.OutcomeNotes).HasMaxLength(2000);

            builder.HasOne(x => x.EmergencyVisit)
                .WithMany(v => v.CodeActivations)
                .HasForeignKey(x => x.EmergencyVisitId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ActivatedByUser)
                .WithMany()
                .HasForeignKey(x => x.ActivatedByUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.ResuscitationLeaderDoctor)
                .WithMany()
                .HasForeignKey(x => x.ResuscitationLeaderDoctorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.EmergencyVisitId, x.ActivatedAt });
        }
    }
}

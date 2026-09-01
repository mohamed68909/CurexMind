using CurexMind.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurexMind.API.EntitiesConfigurations
{
    public class InsuranceCompanyConfiguration : IEntityTypeConfiguration<InsuranceCompany>
    {
        public void Configure(EntityTypeBuilder<InsuranceCompany> builder)
        {
            builder.ToTable("InsuranceCompanies");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CompanyName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.PayerCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ContactEmail).HasMaxLength(100).IsRequired();
            builder.Property(x => x.ContactPhone).HasMaxLength(50).IsRequired();
            builder.Property(x => x.TaxNumber).HasMaxLength(50);

            builder.HasIndex(x => x.CompanyName);
            builder.HasIndex(x => x.PayerCode).IsUnique();
        }
    }

    public class InsurancePlanConfiguration : IEntityTypeConfiguration<InsurancePlan>
    {
        public void Configure(EntityTypeBuilder<InsurancePlan> builder)
        {
            builder.ToTable("InsurancePlans");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PlanName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.NetworkTier).HasMaxLength(100).IsRequired();
            builder.Property(x => x.CoveragePercentage).HasPrecision(18, 2);
            builder.Property(x => x.FixedCoPayEGP).HasPrecision(18, 2);
            builder.Property(x => x.AnnualDeductibleEGP).HasPrecision(18, 2);
            builder.Property(x => x.MaxAnnualBenefitEGP).HasPrecision(18, 2);

            builder.HasOne(x => x.InsuranceCompany)
                .WithMany(c => c.Plans)
                .HasForeignKey(x => x.InsuranceCompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class PatientInsurancePolicyConfiguration : IEntityTypeConfiguration<PatientInsurancePolicy>
    {
        public void Configure(EntityTypeBuilder<PatientInsurancePolicy> builder)
        {
            builder.ToTable("PatientInsurancePolicies");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PolicyNumber).HasMaxLength(100).IsRequired();
            builder.Property(x => x.MemberId).HasMaxLength(100).IsRequired();
            builder.Property(x => x.AccumulatedDeductiblePaidEGP).HasPrecision(18, 2);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.InsurancePlan)
                .WithMany(p => p.Policies)
                .HasForeignKey(x => x.InsurancePlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.PatientId, x.IsActive });
            builder.HasIndex(x => x.MemberId);
        }
    }

    public class BillingChargeItemConfiguration : IEntityTypeConfiguration<BillingChargeItem>
    {
        public void Configure(EntityTypeBuilder<BillingChargeItem> builder)
        {
            builder.ToTable("BillingChargeItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ServiceCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(300).IsRequired();
            builder.Property(x => x.UnitPriceEGP).HasPrecision(18, 2);
            builder.Property(x => x.TotalAmountEGP).HasPrecision(18, 2);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Encounter)
                .WithMany()
                .HasForeignKey(x => x.EncounterId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.EmergencyVisit)
                .WithMany()
                .HasForeignKey(x => x.EmergencyVisitId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Stay)
                .WithMany()
                .HasForeignKey(x => x.StayId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.SurgeryBooking)
                .WithMany()
                .HasForeignKey(x => x.SurgeryBookingId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Invoice)
                .WithMany()
                .HasForeignKey(x => x.InvoiceId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => new { x.PatientId, x.IsBilled });
        }
    }

    public class MedicalClaimConfiguration : IEntityTypeConfiguration<MedicalClaim>
    {
        public void Configure(EntityTypeBuilder<MedicalClaim> builder)
        {
            builder.ToTable("MedicalClaims");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ClaimNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.PrimaryIcd10Code).HasMaxLength(50).IsRequired();
            builder.Property(x => x.PrimaryDiagnosis).HasMaxLength(300).IsRequired();
            builder.Property(x => x.SecondaryIcd10Code).HasMaxLength(50);
            builder.Property(x => x.TotalClaimAmountEGP).HasPrecision(18, 2);
            builder.Property(x => x.ApprovedAmountEGP).HasPrecision(18, 2);
            builder.Property(x => x.PatientShareEGP).HasPrecision(18, 2);
            builder.Property(x => x.InsuranceShareEGP).HasPrecision(18, 2);
            builder.Property(x => x.DenialReasonCode).HasMaxLength(100);
            builder.Property(x => x.DenialNotes).HasMaxLength(1000);
            builder.Property(x => x.AppealNotes).HasMaxLength(2000);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PatientInsurancePolicy)
                .WithMany()
                .HasForeignKey(x => x.PatientInsurancePolicyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Encounter)
                .WithMany()
                .HasForeignKey(x => x.EncounterId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.EmergencyVisit)
                .WithMany()
                .HasForeignKey(x => x.EmergencyVisitId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.ClaimNumber).IsUnique();
            builder.HasIndex(x => new { x.Status, x.SubmittedAt });
        }
    }

    public class MedicalClaimItemConfiguration : IEntityTypeConfiguration<MedicalClaimItem>
    {
        public void Configure(EntityTypeBuilder<MedicalClaimItem> builder)
        {
            builder.ToTable("MedicalClaimItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ServiceCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(300).IsRequired();
            builder.Property(x => x.UnitPriceEGP).HasPrecision(18, 2);
            builder.Property(x => x.TotalAmountEGP).HasPrecision(18, 2);
            builder.Property(x => x.ApprovedAmountEGP).HasPrecision(18, 2);

            builder.HasOne(x => x.MedicalClaim)
                .WithMany(c => c.Items)
                .HasForeignKey(x => x.MedicalClaimId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class PatientReceiptConfiguration : IEntityTypeConfiguration<PatientReceipt>
    {
        public void Configure(EntityTypeBuilder<PatientReceipt> builder)
        {
            builder.ToTable("PatientReceipts");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ReceiptNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.AmountPaidEGP).HasPrecision(18, 2);
            builder.Property(x => x.TransactionReference).HasMaxLength(100);
            builder.Property(x => x.ReceiptNotes).HasMaxLength(500);

            builder.HasOne(x => x.Invoice)
                .WithMany()
                .HasForeignKey(x => x.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CollectedByUser)
                .WithMany()
                .HasForeignKey(x => x.CollectedByUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.ReceiptNumber).IsUnique();
            builder.HasIndex(x => new { x.InvoiceId, x.PaidAt });
        }
    }
}

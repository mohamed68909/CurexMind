using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class BillingChargeItem : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid? EncounterId { get; set; }
        public ClinicalEncounter? Encounter { get; set; }

        public Guid? EmergencyVisitId { get; set; }
        public EmergencyVisit? EmergencyVisit { get; set; }

        public Guid? StayId { get; set; }
        public Stay? Stay { get; set; }

        public Guid? SurgeryBookingId { get; set; }
        public SurgeryBooking? SurgeryBooking { get; set; }

        public ChargeCategory Category { get; set; } = ChargeCategory.Consultation;
        public string ServiceCode { get; set; } = string.Empty; // e.g. "CONS-01", "LAB-CBC", "RAD-XR-CHEST", "SRG-APP"
        public string Description { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;
        public decimal UnitPriceEGP { get; set; }
        public decimal TotalAmountEGP { get; set; }

        public DateTime ChargedAt { get; set; } = DateTime.UtcNow;
        public bool IsBilled { get; set; }
        public Guid? InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
    }

    public class MedicalClaim : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public string ClaimNumber { get; set; } = string.Empty; // e.g. "CLM-202608-00001"

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid PatientInsurancePolicyId { get; set; }
        public PatientInsurancePolicy? PatientInsurancePolicy { get; set; }

        public Guid? EncounterId { get; set; }
        public ClinicalEncounter? Encounter { get; set; }

        public Guid? EmergencyVisitId { get; set; }
        public EmergencyVisit? EmergencyVisit { get; set; }

        public string PrimaryIcd10Code { get; set; } = string.Empty; // e.g. "I21.9", "K35.80"
        public string PrimaryDiagnosis { get; set; } = string.Empty;
        public string? SecondaryIcd10Code { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;

        public decimal TotalClaimAmountEGP { get; set; }
        public decimal ApprovedAmountEGP { get; set; }
        public decimal PatientShareEGP { get; set; }
        public decimal InsuranceShareEGP { get; set; }

        public string? DenialReasonCode { get; set; } // e.g. "DEN-04: Prior Authorization Missing"
        public string? DenialNotes { get; set; }
        public string? AppealNotes { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime? AdjudicatedAt { get; set; }

        public ICollection<MedicalClaimItem> Items { get; set; } = new List<MedicalClaimItem>();
    }

    public class MedicalClaimItem : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid MedicalClaimId { get; set; }
        public MedicalClaim? MedicalClaim { get; set; }

        public ChargeCategory Category { get; set; }
        public string ServiceCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;
        public decimal UnitPriceEGP { get; set; }
        public decimal TotalAmountEGP { get; set; }
        public decimal ApprovedAmountEGP { get; set; }
        public bool IsCovered { get; set; } = true;
    }

    public class PatientReceipt : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public string ReceiptNumber { get; set; } = string.Empty; // e.g. "RCT-202608-00001"
        public Guid InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public decimal AmountPaidEGP { get; set; }
        public PaymentTenderType PaymentMethod { get; set; } = PaymentTenderType.Cash;
        public string? TransactionReference { get; set; } // e.g. Visa Auth code, InstaPay Ref

        public string? CollectedByUserId { get; set; }
        public ApplicationUser? CollectedByUser { get; set; }

        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
        public string? ReceiptNotes { get; set; }
    }
}

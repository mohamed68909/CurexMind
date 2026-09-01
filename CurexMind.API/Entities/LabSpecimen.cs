using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class LabSpecimen : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public string AccessionNumber { get; set; } = string.Empty; // e.g. "LAB-202608-00001"
        public string BarcodeString => AccessionNumber;

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid? DiagnosticOrderId { get; set; }
        public DiagnosticOrder? DiagnosticOrder { get; set; }

        public SpecimenType SpecimenType { get; set; } = SpecimenType.WholeBlood;
        public string CollectionTube { get; set; } = "EDTA K2 (Lavender)"; // EDTA, SST Gel, Citrate, Plain

        public DateTime? CollectedAt { get; set; }
        public string? CollectedByStaffId { get; set; }
        public ApplicationUser? CollectedByStaff { get; set; }

        public DateTime? ReceivedAt { get; set; }
        public string? ReceivedByStaffId { get; set; }
        public ApplicationUser? ReceivedByStaff { get; set; }

        public SpecimenStatus Status { get; set; } = SpecimenStatus.Ordered;
        public SpecimenRejectionReason RejectionReason { get; set; } = SpecimenRejectionReason.None;
        public string? RejectionNotes { get; set; }

        public ICollection<LabTestParameterResult> Results { get; set; } = new List<LabTestParameterResult>();
        public LabVerificationReport? VerificationReport { get; set; }
    }

    public class LabTestParameterResult : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid LabSpecimenId { get; set; }
        public LabSpecimen? LabSpecimen { get; set; }

        public Guid? DiagnosticOrderItemId { get; set; }
        public DiagnosticOrderItem? DiagnosticOrderItem { get; set; }

        public string ParameterCode { get; set; } = string.Empty; // e.g. "K", "CREAT", "HGB"
        public string ParameterName { get; set; } = string.Empty; // e.g. "Potassium", "Creatinine"

        public decimal? NumericValue { get; set; }
        public string? TextValue { get; set; }
        public string Unit { get; set; } = string.Empty; // e.g. "mmol/L", "mg/dL"

        public decimal? ReferenceRangeLow { get; set; }
        public decimal? ReferenceRangeHigh { get; set; }
        public decimal? CriticalLow { get; set; }
        public decimal? CriticalHigh { get; set; }

        public ResultFlag Flag { get; set; } = ResultFlag.Normal;

        // Delta Check against previous patient result
        public decimal? PreviousValue { get; set; }
        public DateTime? PreviousResultDate { get; set; }
        public double? DeltaChangePercent { get; set; }
        public bool IsDeltaFlagged { get; set; }

        public string? PerformedByTechId { get; set; }
        public ApplicationUser? PerformedByTech { get; set; }
        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;
    }

    public class LabVerificationReport : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid LabSpecimenId { get; set; }
        public LabSpecimen? LabSpecimen { get; set; }

        public string? VerifiedByDoctorId { get; set; }
        public ApplicationUser? VerifiedByDoctor { get; set; }
        public DateTime? VerifiedAt { get; set; }

        public string? PathologistComments { get; set; }
        public bool IsVerified { get; set; }

        public bool HasPanicValues { get; set; }
        public bool IsPanicAlertNotified { get; set; }

        public string? PanicAcknowledgedByDoctorId { get; set; }
        public ApplicationUser? PanicAcknowledgedByDoctor { get; set; }
        public DateTime? PanicAcknowledgedAt { get; set; }
        public string? PanicAcknowledgeNotes { get; set; }
    }
}

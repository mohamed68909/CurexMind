using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class DiagnosticOrder : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string OrderNumber { get; set; } = string.Empty;

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public Guid? EncounterId { get; set; }
        public ClinicalEncounter? Encounter { get; set; }

        public DiagnosticOrderType OrderType { get; set; } = DiagnosticOrderType.Laboratory;
        public DiagnosticOrderPriority Priority { get; set; } = DiagnosticOrderPriority.Routine;
        public DiagnosticOrderStatus Status { get; set; } = DiagnosticOrderStatus.Ordered;

        public string ClinicalIndication { get; set; } = string.Empty;
        public DateTime OrderedDate { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }

        public ICollection<DiagnosticOrderItem> Items { get; set; } = new List<DiagnosticOrderItem>();
    }

    public class DiagnosticOrderItem : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid DiagnosticOrderId { get; set; }
        public DiagnosticOrder? DiagnosticOrder { get; set; }

        public string TestCode { get; set; } = string.Empty; // e.g. "CBC", "XRAY-CHEST"
        public string TestName { get; set; } = string.Empty;
        public DiagnosticOrderStatus Status { get; set; } = DiagnosticOrderStatus.Ordered;
        public string? ResultSummary { get; set; }
        public string? Notes { get; set; }
    }
}

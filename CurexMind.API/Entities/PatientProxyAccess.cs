using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class PatientProxyAccess : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; } // The patient (e.g. minor child or dependent elderly)
        public Patient? Patient { get; set; }

        public string ProxyUserId { get; set; } = string.Empty; // The authorized proxy user (e.g. parent)
        public ApplicationUser? ProxyUser { get; set; }

        public ProxyRelationshipType Relationship { get; set; }
        public bool HasAccessToRecords { get; set; } = true;
        public bool HasAccessToAppointments { get; set; } = true;
        public bool HasAccessToBilling { get; set; } = true;

        public ProxyAccessStatus Status { get; set; } = ProxyAccessStatus.Active;
        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }
    }

    public class PortalSecureMessage : Auditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public PortalMessageSenderType SenderType { get; set; }
        public string SenderUserId { get; set; } = string.Empty;
        public ApplicationUser? SenderUser { get; set; }

        public string Subject { get; set; } = string.Empty;
        public string MessageBody { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
    }
}

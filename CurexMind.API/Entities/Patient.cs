using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public sealed class Patient : Auditable
    {
        public Guid PatientId { get; set; } = Guid.CreateVersion7();
        public string MedicalRecordNumber { get; set; } = string.Empty;
        public string? NationalId { get; set; }
        public string? PassportNumber { get; set; }

        public Gender Gender { get; set; } = Gender.Other;
        public BloodType BloodType { get; set; } = BloodType.Unknown;
        public SocialStatus SocialStatus { get; set; } = SocialStatus.Single;
        public DateTime DateOfBirth { get; set; }

        public string? Occupation { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Governorate { get; set; }
        public string? Notes { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        // Navigation Collections
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public ICollection<Stay> Stays { get; set; } = new List<Stay>();
        public ICollection<Operation> Operations { get; set; } = new List<Operation>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        // Phase 2 PMI Collections
        public ICollection<EmergencyContact> EmergencyContacts { get; set; } = new List<EmergencyContact>();
        public ICollection<PatientAllergy> Allergies { get; set; } = new List<PatientAllergy>();
        public ICollection<PatientCondition> Conditions { get; set; } = new List<PatientCondition>();
        public ICollection<VitalSigns> VitalSignsRecords { get; set; } = new List<VitalSigns>();
        public ICollection<PatientDocument> Documents { get; set; } = new List<PatientDocument>();
    }
}

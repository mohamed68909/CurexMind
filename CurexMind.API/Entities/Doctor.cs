using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public sealed class Doctor : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string? SubSpecialty { get; set; }
        public string LicenseNumber { get; set; } = string.Empty;
        public string Qualifications { get; set; } = string.Empty;
        public string Certifications { get; set; } = string.Empty;
        public Gender Gender { get; set; } = Gender.Male;
        public int YearsOfExperience { get; set; }
        public int ConsultationDurationMinutes { get; set; } = 30;
        public string Languages { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Bio { get; set; } = string.Empty;

        public Guid ClinicId { get; set; }
        public string UserId { get; set; } = string.Empty;

        public Clinic Clinic { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;

        public ICollection<Operation> Operations { get; set; } = new List<Operation>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}

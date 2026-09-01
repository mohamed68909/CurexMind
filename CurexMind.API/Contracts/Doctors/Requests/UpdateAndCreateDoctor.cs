using CurexMind.API.Enums;
using Microsoft.AspNetCore.Http;

namespace CurexMind.API.Contracts.Doctors.Requests
{
    public class CreateDoctorRequest
    {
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
        public string Bio { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public IFormFile? ProfileImage { get; set; }
        public Guid ClinicId { get; set; }
    }

    public class UpdateDoctorRequest
    {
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
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public IFormFile? NewProfileImage { get; set; }
        public Guid ClinicId { get; set; }
    }
}

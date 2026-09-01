using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class Clinic : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public TimeSpan? OpeningTime { get; set; }
        public TimeSpan? ClosingTime { get; set; }
        public string? WorkingDays { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
        public ICollection<ApplicationUser> StaffMembers { get; set; } = new List<ApplicationUser>();
    }
}

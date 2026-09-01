using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class Room : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ClinicId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public RoomType Type { get; set; } = RoomType.Consultation;
        public bool IsActive { get; set; } = true;
        public string? Notes { get; set; }

        public Clinic Clinic { get; set; } = default!;

        public ICollection<Bed> Beds { get; set; } = new List<Bed>();
    }
}

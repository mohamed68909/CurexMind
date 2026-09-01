using CurexMind.API.Enums;
using CurexMind.API.Settings;

namespace CurexMind.API.Entities
{
    public class Bed : Auditable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid RoomId { get; set; }
        public Room? Room { get; set; }

        public string BedNumber { get; set; } = string.Empty; // e.g. "Bed-1", "Bed-A"
        public BedStatus Status { get; set; } = BedStatus.Available;
        public decimal DailyRateEGP { get; set; }

        public string? Notes { get; set; }

        public ICollection<Stay> Stays { get; set; } = new List<Stay>();
    }
}

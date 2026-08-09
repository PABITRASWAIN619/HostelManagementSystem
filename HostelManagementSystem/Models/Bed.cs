using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostelManagementSystem.Models
{
    public class Bed
    {
        public int Id { get; set; }

        [Required]
        public string BedNumber { get; set; } = string.Empty;

        public bool IsOccupied { get; set; } = false;

        public int RoomId { get; set; }

        [ForeignKey(nameof(RoomId))]
        public Room Room { get; set; } = null!;

        // One Bed = One Resident
        public Resident? Resident { get; set; }
    }
}
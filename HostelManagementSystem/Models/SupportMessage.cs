using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostelManagementSystem.Models
{
    public class SupportMessage
    {
        public int Id { get; set; }

        // Resident
        public int ResidentId { get; set; }

        [ForeignKey(nameof(ResidentId))]
        public Resident? Resident { get; set; }

        // Hostel
        public int HostelId { get; set; }

        [ForeignKey(nameof(HostelId))]
        public Hostel? Hostel { get; set; }

        // Subject
        [Required]
        [StringLength(100)]
        public string Subject { get; set; } = string.Empty;

        // Resident Message
        [Required]
        public string Message { get; set; } = string.Empty;

        // Owner Reply
        public string? Reply { get; set; }

        // Read Status
        public bool IsRead { get; set; } = false;

        // Reply Status
        public bool IsReplied { get; set; } = false;

        // Date
        public DateTime SentDate { get; set; } = DateTime.Now;
    }
}
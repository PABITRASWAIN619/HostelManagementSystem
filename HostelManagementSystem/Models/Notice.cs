using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostelManagementSystem.Models
{
    public class Notice
    {
        public int Id { get; set; }

        public int HostelId { get; set; }

        [ForeignKey(nameof(HostelId))]
        public Hostel? Hostel { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "";

        [Required]
        public string Message { get; set; } = "";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
    }
}
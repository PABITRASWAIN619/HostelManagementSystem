using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.Models
{
    public class Rule
    {
        public int Id { get; set; }

        public int HostelId { get; set; }

        public Hostel? Hostel { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";
    }
}
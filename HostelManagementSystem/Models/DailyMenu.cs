using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostelManagementSystem.Models
{
    public class DailyMenu
    {
        public int Id { get; set; }

        public int HostelId { get; set; }

        [ForeignKey("HostelId")]
        public Hostel? Hostel { get; set; }

        public DateTime MenuDate { get; set; }

        public string? Breakfast { get; set; }

        public string? Lunch { get; set; }

        public string? Snacks { get; set; }

        public string? Dinner { get; set; }
    }
}
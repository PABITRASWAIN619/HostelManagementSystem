using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HostelManagementSystem.Models
{
    public class Room
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Room Number is required")]
        public string RoomNumber { get; set; } = string.Empty;


        [Required(ErrorMessage = "Total Beds is required")]
        [Range(1, 20)]
        public int TotalBeds { get; set; }


        [Required(ErrorMessage = "Floor is required")]
        public string Floor { get; set; } = string.Empty;


        [Required(ErrorMessage = "Room Type is required")]
        public string RoomType { get; set; } = string.Empty;


        public decimal MonthlyRent { get; set; }


        public bool IsActive { get; set; } = true;


        public int HostelId { get; set; }


        [ForeignKey(nameof(HostelId))]
        [ValidateNever]
        public Hostel? Hostel { get; set; }


        [ValidateNever]
        public ICollection<Bed> Beds { get; set; } = new List<Bed>();


        [NotMapped]
        public int OccupiedBeds
        {
            get
            {
                return Beds.Count(b => b.IsOccupied);
            }
        }


        [NotMapped]
        public int AvailableBeds
        {
            get
            {
                return TotalBeds - OccupiedBeds;
            }
        }


        [NotMapped]
        public string Status
        {
            get
            {
                return AvailableBeds == 0 ? "FULL" : "AVAILABLE";
            }
        }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostelManagementSystem.Models
{
    public class Hostel
    {

        public int Id { get; set; }



        [Required]
        public string HostelName { get; set; } = string.Empty;



        [Required]
        public string HostelType { get; set; } = string.Empty;



        [Required]
        public string OwnerName { get; set; } = string.Empty;



        // OWNER RELATIONSHIP

        public string? OwnerId { get; set; }


        [ForeignKey(nameof(OwnerId))]
        public ApplicationUser? Owner { get; set; }




        [Required]
        public string PhoneNumber { get; set; } = string.Empty;



        [Required]
        public string Email { get; set; } = string.Empty;



        [Required]
        public string Address { get; set; } = string.Empty;



        [Required]
        public string City { get; set; } = string.Empty;



        [Required]
        public string State { get; set; } = string.Empty;



        [Required]
        public string PinCode { get; set; } = string.Empty;



        public string? Description { get; set; }



        public DateTime CreatedDate { get; set; }
            = DateTime.Now;




        // HOSTEL -> ROOMS

        public ICollection<Room> Rooms { get; set; }
            = new List<Room>();




        // HOSTEL -> RESIDENTS

        public ICollection<Resident> Residents { get; set; }
            = new List<Resident>();

    }
}
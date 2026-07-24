using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostelManagementSystem.Models
{
    public class Hostel
    {
        public int Id { get; set; }


        [Required]
        [Display(Name = "Hostel Name")]
        public string HostelName { get; set; } = string.Empty;



        [Required]
        [Display(Name = "Hostel Type")]
        public string HostelType { get; set; } = string.Empty;



        [Required]
        [Display(Name = "Owner Name")]
        public string OwnerName { get; set; } = string.Empty;



        // ==========================
        // OWNER IDENTITY RELATIONSHIP
        // ==========================

        public string? OwnerId { get; set; }


        [ForeignKey(nameof(OwnerId))]
        public ApplicationUser? Owner { get; set; }



        // ==========================
        // CONTACT DETAILS
        // ==========================


        [Required]
        public string PhoneNumber { get; set; } = string.Empty;



        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;



        // ==========================
        // ADDRESS
        // ==========================


        [Required]
        public string Address { get; set; } = string.Empty;



        [Required]
        public string City { get; set; } = string.Empty;



        [Required]
        public string State { get; set; } = string.Empty;



        [Required]
        [Display(Name = "Pin Code")]
        public string PinCode { get; set; } = string.Empty;



        public string? Description { get; set; }



        public DateTime CreatedDate { get; set; }
            = DateTime.Now;



        // ==========================
        // HOSTEL RELATIONSHIPS
        // ==========================


        // One Hostel -> Many Rooms

        public ICollection<Room> Rooms { get; set; }
            = new List<Room>();



        // One Hostel -> Many Residents

        public ICollection<Resident> Residents { get; set; }
            = new List<Resident>();

    }
}
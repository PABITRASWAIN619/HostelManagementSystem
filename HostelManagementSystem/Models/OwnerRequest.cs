using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.Models
{
    public class OwnerRequest
    {
        public int Id { get; set; }

        [Required]
        public string OwnerName { get; set; } = "";

        [Required]
        public string HostelName { get; set; } = "";

        [Required]
        public string HostelType { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string PhoneNumber { get; set; } = "";

        [Required]
        public string Address { get; set; } = "";

        [Required]
        public string City { get; set; } = "";

        [Required]
        public string State { get; set; } = "";

        [Required]
        public string PinCode { get; set; } = "";

        public string? Message { get; set; }

        public bool IsApproved { get; set; } = false;

        public DateTime RequestDate { get; set; } = DateTime.Now;
    }
}
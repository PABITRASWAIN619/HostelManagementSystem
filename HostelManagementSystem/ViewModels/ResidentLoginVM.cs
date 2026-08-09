using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.ViewModels
{
    public class ResidentLoginVM
    {
        [Required]
        [Display(Name = "Hostel Login ID")]
        public string HostelLoginId { get; set; } = "";

        [Required]
        [Display(Name = "Mobile Number")]
        public string PhoneNumber { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
    }
}
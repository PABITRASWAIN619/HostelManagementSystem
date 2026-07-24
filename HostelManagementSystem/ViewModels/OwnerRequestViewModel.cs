using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.ViewModels
{
    public class OwnerRequestViewModel
    {
        [Required]
        public string OwnerName { get; set; } = string.Empty;

        [Required]
        public string HostelName { get; set; } = string.Empty;

        [Required]
        public string HostelType { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string State { get; set; } = string.Empty;

        [Required]
        public string PinCode { get; set; } = string.Empty;

        public string? Message { get; set; }
    }
}
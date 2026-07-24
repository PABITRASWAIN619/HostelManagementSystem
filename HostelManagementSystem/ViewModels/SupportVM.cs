using HostelManagementSystem.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.ViewModels
{
    public class SupportVM
    {
        // Hostel Information
        public string HostelName { get; set; } = "";

        public string OwnerName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Phone { get; set; } = "";

        // Support Form
        [Required(ErrorMessage = "Subject is required")]
        public string Subject { get; set; } = "";

        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; } = "";

        // Resident Support History
        public List<SupportMessage> Messages { get; set; } = new List<SupportMessage>();
    }
}
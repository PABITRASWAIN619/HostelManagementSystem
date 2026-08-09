using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string FullName { get; set; } = string.Empty;


        public bool IsActive { get; set; } = true;


        public DateTime CreatedDate { get; set; } = DateTime.Now;


        // Owner can have multiple hostels
        public ICollection<Hostel> Hostels { get; set; }
            = new List<Hostel>();
    }
}
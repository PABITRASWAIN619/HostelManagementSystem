using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HostelManagementSystem.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        public int ResidentId { get; set; }

        [ForeignKey(nameof(ResidentId))]
        [ValidateNever]
        public Resident? Resident { get; set; }

        public int? HostelId { get; set; }

        [ForeignKey(nameof(HostelId))]
        [ValidateNever]
        public Hostel? Hostel { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        // NEW
        public DateTime DueDate { get; set; }

        [Required]
        public string PaymentMode { get; set; } = "Cash";

        public string Status { get; set; } = "Pending";

        public string? Remarks { get; set; }

        // NEW
        public bool ReminderSent { get; set; } = false;

        public bool OverdueReminderSent { get; set; } = false;
    }
}
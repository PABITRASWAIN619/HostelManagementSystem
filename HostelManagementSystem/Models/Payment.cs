using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HostelManagementSystem.Models
{
    public class Payment
    {
        // SQL SERVER AUTO GENERATES THIS
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        // =========================
        // RESIDENT
        // =========================

        [Required]
        public int ResidentId { get; set; }

        [ForeignKey(nameof(ResidentId))]
        [ValidateNever]
        public Resident? Resident { get; set; }


        // =========================
        // HOSTEL
        // =========================

        public int? HostelId { get; set; }

        [ForeignKey(nameof(HostelId))]
        [ValidateNever]
        public Hostel? Hostel { get; set; }


        // =========================
        // PAYMENT DETAILS
        // =========================

        [Required]
        public decimal Amount { get; set; }


        public DateTime PaymentDate { get; set; } = DateTime.Now;


        // Payment due date
        public DateTime DueDate { get; set; }


        [Required]
        public string PaymentMode { get; set; } = "Cash";


        public string Status { get; set; } = "Pending";


        public string? Remarks { get; set; }


        // =========================
        // REMINDERS
        // =========================

        public bool ReminderSent { get; set; } = false;


        public bool OverdueReminderSent { get; set; } = false;
    }
}
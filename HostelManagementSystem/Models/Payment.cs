using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HostelManagementSystem.Models
{
    public class Payment
    {
<<<<<<< HEAD
        // SQL SERVER AUTO GENERATES THIS
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        // =========================
        // RESIDENT
        // =========================

=======
        public int Id { get; set; }

>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        [Required]
        public int ResidentId { get; set; }

        [ForeignKey(nameof(ResidentId))]
        [ValidateNever]
        public Resident? Resident { get; set; }

<<<<<<< HEAD

        // =========================
        // HOSTEL
        // =========================

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public int? HostelId { get; set; }

        [ForeignKey(nameof(HostelId))]
        [ValidateNever]
        public Hostel? Hostel { get; set; }

<<<<<<< HEAD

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


=======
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

>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public bool OverdueReminderSent { get; set; } = false;
    }
}
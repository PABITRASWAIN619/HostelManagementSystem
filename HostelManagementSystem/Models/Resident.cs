using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HostelManagementSystem.Models
{
    public class Resident
    {
        public int Id { get; set; }

        // ======================
        // PERSONAL DETAILS
        // ======================

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = "";

        [Required]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = "";

        [EmailAddress]
        public string? Email { get; set; }

        // Profile Photo
        public string? PhotoPath { get; set; }

        [NotMapped]
        [ValidateNever]
        public IFormFile? PhotoFile { get; set; }

        public string? AadhaarNumber { get; set; }

        public string? Address { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; } = "";

        // ======================
        // CHECK IN / OUT
        // ======================

        public DateTime CheckInDate { get; set; }

        public DateTime? CheckOutDate { get; set; }

        public decimal MonthlyRent { get; set; }

        public decimal SecurityDeposit { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsBlocked { get; set; } = false;

        public string? BlockReason { get; set; }

<<<<<<< HEAD
        // ======================
        // PAYMENT
        // ======================

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public DateTime NextPaymentDate { get; set; }
            = DateTime.Today.AddMonths(1);

        public bool RentPaid { get; set; }

<<<<<<< HEAD
        // ==========================================
        // PAYMENT REMINDER TRACKING
        // ==========================================

        // Stores the payment date for which
        // 5-day warning email was already sent.
        public DateTime? RentReminderSentDate { get; set; }

        // Stores the payment date for which
        // overdue email was already sent.
        public DateTime? OverdueReminderSentDate { get; set; }

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        // ======================
        // HOSTEL
        // ======================

        public int HostelId { get; set; }

        [ForeignKey(nameof(HostelId))]
        [ValidateNever]
        public Hostel? Hostel { get; set; }

        // ======================
        // BED
        // ======================

        public int BedId { get; set; }

        [ForeignKey(nameof(BedId))]
        [ValidateNever]
        public Bed? Bed { get; set; }

        // ======================
        // LOGIN
        // ======================

        [StringLength(20)]
        public string? HostelLoginId { get; set; }

        [StringLength(6)]
        public string? LoginOTP { get; set; }

        public DateTime? OTPExpiry { get; set; }

        public bool IsVerified { get; set; } = false;

        // ======================
        // NEW FEATURES
        // ======================

        // Emergency Contact
        public string? EmergencyContactName { get; set; }

        public string? EmergencyContactNumber { get; set; }

        // Parent Information
        public string? FatherName { get; set; }

        public string? MotherName { get; set; }

        // Blood Group
        public string? BloodGroup { get; set; }

        // Occupation
        public string? Occupation { get; set; }

        // College / Company
        public string? InstituteName { get; set; }

<<<<<<< HEAD
        // ======================
        // NOTIFICATIONS
        // ======================

=======
        // Notification Preference
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public bool EmailNotification { get; set; } = true;

        public bool SmsNotification { get; set; } = true;

<<<<<<< HEAD
        // ======================
        // LAST LOGIN
        // ======================

=======
        // Last Login
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        public DateTime? LastLogin { get; set; }

        // ======================
        // PAYMENTS
        // ======================

        [ValidateNever]
        public ICollection<Payment> Payments { get; set; }
            = new List<Payment>();
    }
}
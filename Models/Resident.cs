using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;


namespace HostelManagementSystem.Models
{
    public class Resident
    {

        public int Id { get; set; }



        [Required]
        public string FullName { get; set; } = string.Empty;



        [Required]
        public string PhoneNumber { get; set; } = string.Empty;



        [EmailAddress]
        public string? Email { get; set; }



        public string? PhotoPath { get; set; }



        [NotMapped]
        [ValidateNever]
        public IFormFile? PhotoFile { get; set; }




        public string? AadhaarNumber { get; set; }



        public string? Address { get; set; }



        public DateTime DateOfBirth { get; set; }



        public string Gender { get; set; } = string.Empty;




        // =====================
        // HOSTEL RELATION
        // =====================

        public int HostelId { get; set; }


        [ForeignKey(nameof(HostelId))]
        [ValidateNever]
        public Hostel? Hostel { get; set; }





        public DateTime CheckInDate { get; set; }



        public DateTime? CheckOutDate { get; set; }




        public decimal MonthlyRent { get; set; }



        public decimal SecurityDeposit { get; set; }



        public bool IsActive { get; set; } = true;



        public bool IsBlocked { get; set; } = false;



        public string? BlockReason { get; set; }



        public DateTime NextPaymentDate { get; set; }
            = DateTime.Today.AddMonths(1);



        public bool RentPaid { get; set; } = false;




        // =====================
        // BED RELATION
        // =====================


        public int BedId { get; set; }



        [ForeignKey(nameof(BedId))]
        [ValidateNever]
        public Bed? Bed { get; set; }




        // =====================
        // PAYMENT RELATION
        // =====================


        [ValidateNever]
        public ICollection<Payment> Payments { get; set; }
            = new List<Payment>();

    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;


namespace HostelManagementSystem.Models
{
    public class Payment
    {

        public int Id { get; set; }



        [Required]
        public decimal Amount { get; set; }



        public DateTime PaymentDate { get; set; }
            = DateTime.Now;




        [Required]
        public string PaymentMode { get; set; }
            = string.Empty;




        public string? Remarks { get; set; }




        // RESIDENT RELATION


        public int ResidentId { get; set; }



        [ForeignKey(nameof(ResidentId))]
        [ValidateNever]
        public Resident? Resident { get; set; }

    }
}
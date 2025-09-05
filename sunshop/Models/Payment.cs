using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sunshop.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }  // Ví dụ: "Credit Card", "COD"

        
        public decimal Amount { get; set; }


        public DateTime PaymentDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; }  // "Pending", "Completed", "Failed"

        public string? Notes { get; set; }

        // Navigation property
        public virtual Order Order { get; set; }
    }
}

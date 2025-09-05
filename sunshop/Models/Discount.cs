using System.ComponentModel.DataAnnotations;

namespace sunshop.Models
{
    public class Discount
    {
        public int DiscountId { get; set; }

        [Required]
        public string Code { get; set; } // Ví dụ: SUN50

        public decimal? DiscountPercent { get; set; } // ví dụ: 10%

        public decimal? DiscountAmount { get; set; } // hoặc 50000 VNĐ

        public DateTime? ExpirationDate { get; set; }
        
        public bool IsActive { get; set; } = true;

        public int? MaxUses { get; set; }

        public int TimesUsed { get; set; }
    }

}

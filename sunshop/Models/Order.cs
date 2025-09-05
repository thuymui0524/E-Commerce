using sunshop.Models;
using System.ComponentModel.DataAnnotations.Schema;
namespace sunshop.Models
{

    public class Order
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public int UserId { get; set; }

        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; }
        public string PaymentMethod { get; set; }
        public string ShippingMethod { get; set; }
        public string OrderStatus { get; set; }
        public int? DiscountId { get; set; } // liên kết mã giảm giá (nullable)

        [ForeignKey("DiscountId")]
        public virtual Discount Discount { get; set; }

        public decimal DiscountAmount { get; set; } // Số tiền được giảm


        public virtual Payment Payment { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

    }
}

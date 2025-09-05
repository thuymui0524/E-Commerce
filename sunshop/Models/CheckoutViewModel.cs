using System.ComponentModel.DataAnnotations;

namespace sunshop.Models
{
    public class CheckoutViewModel
    {
        public List<CartItem>? CartItems { get; set; }

        [Required]
        public string ShippingAddress { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        public string ShippingMethod { get; set; }

        public string DiscountCode { get; set; }

        // Nếu vẫn muốn cập nhật tên, email từ form:
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }

}

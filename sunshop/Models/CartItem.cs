using System.ComponentModel.DataAnnotations.Schema;

namespace sunshop.Models
{
    public class CartItem
    {
        public int CartItemId { get; set; }
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string Size { get; set; }     // thêm trường Size
        public string Color { get; set; }
        [NotMapped]
        public decimal TotalPrice => Product != null ? Quantity * Product.Price : 0;

        // Ảnh đại diện (lấy từ Product)
        [NotMapped]
        public string Image => Product?.Image;

        public virtual Cart Cart { get; set; }
        public virtual Product Product { get; set; }
    }

}

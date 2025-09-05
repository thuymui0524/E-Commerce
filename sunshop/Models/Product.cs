using System.ComponentModel.DataAnnotations;

namespace sunshop.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Giá sản phẩm là bắt buộc.")]
        public decimal Price { get; set; }

        public string Size { get; set; }
        public string Color { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc.")]
        public int Quantity { get; set; }

        public string Image { get; set; }

        public string Description { get; set; }

        [Required(ErrorMessage = "Danh mục là bắt buộc.")]
        [Display(Name = "Danh mục")]
        public int? CategoryId { get; set; }

        public virtual Category Category { get; set; }
        public ICollection<ProductImage> ProductImages { get; set; }
    }

}

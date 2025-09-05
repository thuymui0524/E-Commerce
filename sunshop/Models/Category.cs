using System.ComponentModel.DataAnnotations;

namespace sunshop.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        // Mối quan hệ 1-N: 1 Category -> N Products
        public virtual ICollection<Product> Products { get; set; }
        public Category()
        {
            Products = new List<Product>(); // Khởi tạo để tránh null
        }
    }

}

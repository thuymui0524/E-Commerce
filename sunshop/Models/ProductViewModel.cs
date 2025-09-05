using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace sunshop.ViewModels
{
    public class ProductViewModel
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

        [Required(ErrorMessage = "Danh mục là bắt buộc.")]
        public int? CategoryId { get; set; }

        public string Description { get; set; }

       
        public IFormFile ImageFile { get; set; }

        public List<IFormFile> ImageFiles { get; set; }

        public string? Image { get; set; }
    }
}

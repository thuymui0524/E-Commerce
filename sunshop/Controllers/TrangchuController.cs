using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sunshop.Models;

namespace sunshop.Controllers
{
    public class TrangchuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrangchuController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var featuredProducts = _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.ProductId)
                .Take(8)
                .ToList();

            return View(featuredProducts);
        }
        public IActionResult Details(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)      // load ảnh chi tiết
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null) return NotFound();

            // Tách màu sắc và kích thước ra danh sách
            var colors = product.Color?.Split(',').Select(c => c.Trim()).ToList() ?? new List<string>();
            var sizes = product.Size?.Split(',').Select(s => s.Trim()).ToList() ?? new List<string>();

            // Lấy danh sách ảnh chi tiết dưới dạng list string path
            var detailImages = product.ProductImages?
                .Select(pi => pi.ImagePath)
                .ToList() ?? new List<string>();
            var relatedProducts = _context.Products
                .Where(p => p.CategoryId == product.CategoryId && p.ProductId != id)
                .Take(5)
                .ToList();
            var viewModel = new ProductDetailViewModel
            {
                Product = product,
                AvailableColors = colors,
                AvailableSizes = sizes,
                DetailImages = detailImages,
                RelatedProducts = relatedProducts
            };

            return View(viewModel);
        }
        public IActionResult Search(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu không có từ khóa, trả về toàn bộ sản phẩm
                var allProducts = _context.Products.Include(p => p.Category).ToList();
                return View("Search", allProducts);
            }

            // Tìm kiếm sản phẩm theo tên hoặc tên danh mục, không phân biệt hoa thường
            var products = _context.Products
                .Include(p => p.Category)
                .Where(p =>
                    p.Name.ToLower().Contains(keyword.ToLower()) ||
                    p.Category.Name.ToLower().Contains(keyword.ToLower())
                )
                .ToList();

            return View("Search", products);
        }



    }
}

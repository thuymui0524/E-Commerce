using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sunshop.Models;

namespace sunshop.Controllers
{
    public class ProductPageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductPageController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(int? categoryId, int? minPrice, int? maxPrice, int page = 1)
        {
            int pageSize = 9;
            var products = _context.Products.AsQueryable();

            if (categoryId.HasValue)
                products = products.Where(p => p.CategoryId == categoryId.Value);

            if (minPrice.HasValue)
                products = products.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                products = products.Where(p => p.Price <= maxPrice.Value);

            int totalProducts = products.Count();
            var pagedProducts = products.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var viewModel = new ProductListViewModel
            {
                Categories = _context.Categories.ToList(),
                
                Products = pagedProducts,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalProducts / (double)pageSize)
            };

            return View(viewModel);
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

            var viewModel = new ProductDetailViewModel
            {
                Product = product,
                AvailableColors = colors,
                AvailableSizes = sizes,
                DetailImages = detailImages
            };

            return View(viewModel);
        }
    }
}

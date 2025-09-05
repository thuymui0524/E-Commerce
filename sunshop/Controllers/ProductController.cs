using Microsoft.AspNetCore.Mvc;
using sunshop.Models;
using sunshop.ViewModels;
using System.IO;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using sunshop;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductController(ApplicationDbContext context)
    {
        _context = context;
    }
    // Thêm action Index
    public IActionResult Index()
    {
        var products = _context.Products.Include(p => p.Category).ToList();
        return View(products);
    }

    // GET: Form
    public IActionResult Create()
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View(new ProductViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ProductViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(vm);
        }

        string imageName = null;

        if (vm.ImageFile != null && vm.ImageFile.Length > 0)
        {
            imageName = Guid.NewGuid().ToString() + Path.GetExtension(vm.ImageFile.FileName);
            string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", imageName);
            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                vm.ImageFile.CopyTo(stream);
            }
        }

        var product = new Product
        {
            Name = vm.Name,
            Price = vm.Price,
            Size = vm.Size,
            Color = vm.Color,
            Quantity = vm.Quantity,
            CategoryId = vm.CategoryId,
            Description = vm.Description,
            Image = imageName != null ? "/images/" + imageName : null
        };

        _context.Products.Add(product);
        _context.SaveChanges();

        if (vm.ImageFiles != null && vm.ImageFiles.Any())
        {
            foreach (var file in vm.ImageFiles)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                var productImage = new ProductImage
                {
                    ProductId = product.ProductId,
                    ImagePath = "/images/" + fileName
                };
                _context.ProductImages.Add(productImage);
            }
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }


    [HttpGet]
    public IActionResult Delete(int id)
    {
        var product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
        if (product == null)
            return NotFound();

        return View(product);
    }

    // POST: xóa sản phẩm
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var product = _context.Products.Find(id);
        if (product == null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // GET: Product/Edit/5
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = _context.Products
            .Include(p => p.ProductImages)  // nếu có ảnh chi tiết
            .FirstOrDefault(p => p.ProductId == id);

        if (product == null)
        {
            return NotFound();
        }

        // Tách Size, Color thành danh sách để hiển thị nếu cần (còn không thì bỏ)
        var sizes = product.Size?.Split(',').Select(s => s.Trim()).ToList() ?? new List<string>();
        var colors = product.Color?.Split(',').Select(c => c.Trim()).ToList() ?? new List<string>();

        var vm = new ProductViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Price = product.Price,
            Size = product.Size,
            Color = product.Color,
            Quantity = product.Quantity,
            CategoryId = product.CategoryId,
            Description = product.Description,
            Image = product.Image,
            // Nếu muốn, truyền thêm danh sách ảnh chi tiết, hoặc các thuộc tính khác
        };

        ViewBag.Categories = _context.Categories.ToList();
        return View(vm);
    }

    // POST: Product/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ProductViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(vm);
        }

        var product = _context.Products.Find(vm.ProductId);
        if (product == null)
        {
            return NotFound();
        }

        // Cập nhật các trường
        product.Name = vm.Name;
        product.Price = vm.Price;
        product.Size = vm.Size;
        product.Color = vm.Color;
        product.Quantity = vm.Quantity;
        product.CategoryId = vm.CategoryId;
        product.Description = vm.Description;

        // Nếu upload ảnh đại diện mới
        if (vm.ImageFile != null)
        {
            // Xóa ảnh cũ nếu cần

            // Lưu ảnh mới
            string imageName = Guid.NewGuid().ToString() + Path.GetExtension(vm.ImageFile.FileName);
            string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", imageName);
            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                vm.ImageFile.CopyTo(stream);
            }
            product.Image = "/images/" + imageName;
        }

        // Cập nhật ảnh chi tiết nếu có (tương tự như tạo mới)
        if (vm.ImageFiles != null && vm.ImageFiles.Any())
        {
            foreach (var file in vm.ImageFiles)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                var productImage = new ProductImage
                {
                    ProductId = product.ProductId,
                    ImagePath = "/images/" + fileName
                };
                _context.ProductImages.Add(productImage);
            }
        }

        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Details(int id)
    {
        var product = _context.Products
            .Include(p => p.Category)
            .FirstOrDefault(p => p.ProductId == id);

        if (product == null) return NotFound();

        return View(product);
    }
    // GET: Product/Search
    
}

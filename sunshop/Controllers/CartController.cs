using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using sunshop.Models;
using System.Security.Claims;
using sunshop.ViewModels;

namespace sunshop.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy Cart theo CustomerId (ví dụ: session-based hoặc user đăng nhập)
        private Cart GetOrCreateCart(int customerId)
        {
            var cart = _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(c => c.UserId == customerId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = customerId,
                    CreatedDate = DateTime.Now
                };
                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            return cart;
        }

        public IActionResult Index()
        {
            int customerId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (customerId == 0) return RedirectToAction("Login", "Account");

            var cart = _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.UserId == customerId);

            if (cart == null || !cart.CartItems.Any())
            {
                return View(new List<CartItemViewModel>());
            }

            var cartItemsVm = cart.CartItems.Select(ci => new CartItemViewModel
            {
                CartItemId = ci.CartItemId,
                ProductId = ci.ProductId,
                ProductName = ci.Product.Name,
                ProductPrice = ci.Product.Price,
                ProductImage = ci.Product.Image,
                Quantity = ci.Quantity,
                Size = ci.Size,
                Color = ci.Color,
                TotalPrice = ci.Quantity * ci.Product.Price
            }).ToList();

            return View(cartItemsVm);
        }


        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity, string size, string color)
        {
            int customerId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (customerId == 0)
                return RedirectToAction("Login", "Account");

            var cart = GetOrCreateCart(customerId);

            // Tìm cartItem với ProductId, Size, Color trùng
            var cartItem = cart.CartItems.FirstOrDefault(ci =>
                ci.ProductId == productId &&
                ci.Size == size &&
                ci.Color == color);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = quantity,
                    Size = size,
                    Color = color
                };
                _context.CartItems.Add(cartItem);
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult UpdateCart(Dictionary<int, int> Quantities)
        {
            if (Quantities == null) return RedirectToAction("Index");

            int? customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId == null || customerId == 0)
                return RedirectToAction("Login", "Account");

            var cart = _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.UserId == customerId);

            if (cart == null)
                return RedirectToAction("Index");

            foreach (var item in cart.CartItems)
            {
                if (Quantities.ContainsKey(item.CartItemId))
                {
                    int newQty = Quantities[item.CartItemId];
                    if (newQty > 0)
                        item.Quantity = newQty;
                }
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveItem(int cartItemId)
        {
            var cartItem = _context.CartItems.Find(cartItemId);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }

}

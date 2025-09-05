using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sunshop.Models;
using System.Linq;

namespace sunshop.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Checkout()
        {
            int? userId = HttpContext.Session.GetInt32("UserId"); // Lấy UserId từ Session

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = _context.Users.FirstOrDefault(u => u.UserId == userId.Value);

            var cartItems = _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.Cart.UserId == userId.Value)
                .ToList();

            var viewModel = new CheckoutViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                CartItems = cartItems
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult PlaceOrder(CheckoutViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            // Lấy lại cart
            var cartItems = _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.Cart.UserId == userId.Value)
                .ToList();

            // Nếu model không hợp lệ hoặc giỏ rỗng
            //if (!ModelState.IsValid || !cartItems.Any())
            //{
            //    if (!cartItems.Any())
            //    {
            //        ModelState.AddModelError("", "Giỏ hàng trống.");
            //    }

            //    model.CartItems = cartItems;
            //    return View("Checkout", model);
            //}
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                // Debug: Log lỗi ra Console hoặc gắn ViewBag để hiển thị trong view
                ViewBag.Errors = errors;

                model.CartItems = _context.CartItems
                    .Include(c => c.Product)
                    .Where(c => c.Cart.UserId == userId.Value)
                    .ToList();

                return View("Checkout", model);
            }


            // Lấy user từ DB
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId.Value);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Tạo đơn hàng
            // Tạo đơn hàng
            var order = new Order
            {
                OrderDate = DateTime.Now,
                UserId = userId.Value,
                TotalAmount = cartItems.Sum(c => c.Quantity * c.Product.Price),
                DiscountAmount = 0,
                PaymentMethod = model.PaymentMethod,
                ShippingMethod = model.ShippingMethod,
                ShippingAddress = model.ShippingAddress,
                OrderStatus = "Pending" // Thêm dòng này để tránh lỗi
            };


            _context.Orders.Add(order);
            _context.SaveChanges();

            // Chi tiết đơn hàng
            foreach (var item in cartItems)
            {
                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                });
            }

            // Thanh toán
            _context.Payments.Add(new Payment
            {
                OrderId = order.OrderId,
                PaymentMethod = model.PaymentMethod,
                Amount = order.TotalAmount,
                PaymentDate = DateTime.Now,
                Status = "Pending"
            });

            // Xóa giỏ hàng
            _context.CartItems.RemoveRange(cartItems);
            _context.SaveChanges();

            return RedirectToAction("OrderDetails", new { id = order.OrderId });
        }

        public IActionResult OrderDetails(int id)
        {
            var order = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Include(o => o.Payment)
                .Include(o => o.Discount)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public IActionResult OrderSuccess(int id)
        {
            var order = _context.Orders
                .Include(o => o.Discount)
                .Include(o => o.Payment)
                .FirstOrDefault(o => o.OrderId == id);

            return View(order);
        }
    }
}

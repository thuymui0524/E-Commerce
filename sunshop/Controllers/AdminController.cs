using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sunshop.Models;
namespace sunshop.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            return View();
        }

        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.Payment)
                .Include(o => o.Discount)
                .Include(o => o.Payment)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Include(o => o.User) // giả sử bạn có User là navigation property
                .ToListAsync();

            return View(orders);
        }
  

            // Hiển thị danh sách đơn hàng
           

            public async Task<IActionResult> ListOrders()
            {
                var role = HttpContext.Session.GetString("UserRole");
                if (role != "Admin")
                {
                    return RedirectToAction("AccessDenied", "Account");
                }

                var orders = await _context.Orders
                    .Include(o => o.Payment)
                    .ToListAsync();

                return View("ListOrders", orders); // hoặc View nếu view tên là Orders.cshtml
            }
        
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string orderStatus)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }

            order.OrderStatus = orderStatus;
            await _context.SaveChangesAsync();

            return Ok();
        }


    }
}



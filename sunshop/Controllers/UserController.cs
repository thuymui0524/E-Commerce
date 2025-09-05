using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sunshop.Models;


namespace sunshop.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        public IActionResult Customers()
        {
            var customers = _context.Users.Where(u => u.Role == "Customer").ToList();
            return View(customers);
        }

        public IActionResult Admins()
        {
            var admins = _context.Users.Where(u => u.Role == "Admin").ToList();
            return View(admins);
        }
    }

}

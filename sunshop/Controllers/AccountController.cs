using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using sunshop.Models;
using sunshop.ViewModels;
using System.Linq;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Hiển thị form đăng ký
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }


    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = model.Password, // Thực tế nên mã hóa
                Phone = model.Phone,
                Address = model.Address ?? "", // Đảm bảo không null
                Role = "User" // Mặc định là User
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            // Đăng nhập ngay sau khi đăng ký
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserRole", user.Role);

            return RedirectToAction("Index", "Home");
        }

        return View(model);
    }

    // Hiển thị form đăng nhập
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }


    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);
            if (user != null)
            {
                // Lưu session
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetString("FullName", user.FullName);
                // Điều hướng theo Role
                if (user.Role == "Admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "Trangchu");
                }
            }

            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
        }

        return View(model);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}

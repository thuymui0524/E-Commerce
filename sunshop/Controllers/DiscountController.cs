using Microsoft.AspNetCore.Mvc;
using sunshop.Models;

namespace sunshop.Controllers
{
    public class DiscountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DiscountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var discounts = _context.Discounts.ToList();
            return View(discounts);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Discount discount)
        {
            if (ModelState.IsValid)
            {
                _context.Discounts.Add(discount);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(discount);
        }

        //public IActionResult Edit(int id)
        //{
        //    var discount = _context.Discounts.Find(id);
        //    if (discount == null) return NotFound();
        //    return View(discount);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Edit(Discount discount)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Discounts.Update(discount);
        //        _context.SaveChanges();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(discount);
        //}

        [HttpPost]
        public IActionResult UpdateInline(Discount model)
        {
            var discount = _context.Discounts.FirstOrDefault(d => d.DiscountId == model.DiscountId);
            if (discount == null)
                return Json(new { success = false, message = "Không tìm thấy mã." });

            discount.Code = model.Code;
            discount.DiscountPercent = model.DiscountPercent;
            discount.DiscountAmount = model.DiscountAmount;
            discount.ExpirationDate = model.ExpirationDate;
            discount.IsActive = model.IsActive;

            _context.SaveChanges();
            return Json(new { success = true });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var discount = _context.Discounts.Find(id);
            if (discount != null)
            {
                _context.Discounts.Remove(discount);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

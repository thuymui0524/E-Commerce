using Microsoft.AspNetCore.Mvc;

namespace sunshop.Controllers
{
    public class IntroductionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

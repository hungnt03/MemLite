using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    public class ReviewController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

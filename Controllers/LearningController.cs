using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    public class LearningController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

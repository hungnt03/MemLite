using MemLite.Services;
using MemLite.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MemLite.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IWordService _wordService;

        public ReviewController(IWordService wordService)
        {
            _wordService = wordService;
        }

        // GET: /Review/Index
        public async Task<IActionResult> Index()
        {
            // Lấy danh sách từ cần ôn hôm nay
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var words = await _wordService.GetWordsToReviewTodayAsync(userId);

            var model = words.Select(w => new WordDto
            {
                WordId = w.WordId,
                Text = w.Text,
                Meaning = w.Meaning,
                Example = w.Example
            }).ToList();

            return View(model);
        }
    }
}
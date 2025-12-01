using MemLite.Services;
using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    public class FlashcardsController : Controller
    {
        private readonly IWordService _wordService;
        private readonly ILevelService _levelService;

        public FlashcardsController(IWordService wordService, ILevelService levelService)
        {
            _wordService = wordService;
            _levelService = levelService;
        }

        // GET: /Flashcards/Index?levelId=1
        public async Task<IActionResult> Index(int levelId)
        {
            var level = await _levelService.GetLevelByIdAsync(levelId);
            if (level == null) return NotFound();

            var words = await _wordService.GetWordsByLevelAsync(levelId);

            ViewBag.LevelName = level.LevelName;
            return View(words);
        }
    }
}
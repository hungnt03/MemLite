using CsvHelper;
using MemLite.Services;
using MemLite.ViewModels;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using MemLite.Models;

namespace MemLite.Controllers
{
    public class WordController : Controller
    {
        private readonly IWordService _wordService;
        private readonly ILevelService _levelService;

        public WordController(IWordService wordService, ILevelService levelService)
        {
            _wordService = wordService;
            _levelService = levelService;
        }

        // GET: Word?levelId=1
        public async Task<IActionResult> Index(int levelId)
        {
            ViewBag.LevelId = levelId;
            var words = await _wordService.GetWordsByLevelAsync(levelId);
            return View(words);
        }

        // GET: Word/AddOrEdit/0?levelId=1
        public async Task<IActionResult> AddOrEdit(int id = 0, int levelId = 0)
        {
            ViewBag.Title = id == 0 ? "Add Word" : "Edit Word";
            ViewBag.LevelId = levelId;

            if (id == 0)
                return View(new WordDto { LevelId = levelId });

            var word = await _wordService.GetWordByIdAsync(id);
            if (word == null) return NotFound();

            // Convert entity → DTO
            var dto = new WordDto
            {
                WordId = word.WordId,
                LevelId = word.LevelId,
                Text = word.Text,
                Meaning = word.Meaning,
                Example = word.Example,
                AudioUrl = word.AudioUrl,
                ImageUrl = word.ImageUrl
            };
            return View(dto);
        }

        // POST: Word/AddOrEdit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrEdit(WordDto wordDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Title = wordDto.WordId == 0 ? "Add Word" : "Edit Word";
                return View(wordDto);
            }

            // Convert DTO → entity
            var word = new Word
            {
                WordId = wordDto.WordId,
                LevelId = wordDto.LevelId,
                Text = wordDto.Text,
                Meaning = wordDto.Meaning,
                Example = wordDto.Example,
                AudioUrl = wordDto.AudioUrl,
                ImageUrl = wordDto.ImageUrl
            };

            if (wordDto.WordId == 0)
                await _wordService.AddWordAsync(word);
            else
                await _wordService.UpdateWordAsync(word);

            return RedirectToAction(nameof(Index), new { levelId = word.LevelId });
        }

        // GET: Word/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var word = await _wordService.GetWordByIdAsync(id);
            if (word == null) return NotFound();

            await _wordService.DeleteWordAsync(id);
            return RedirectToAction(nameof(Index), new { levelId = word.LevelId });
        }
    }
}
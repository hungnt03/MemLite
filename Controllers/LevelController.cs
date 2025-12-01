using System.Formats.Asn1;
using System.Globalization;
using CsvHelper;
using MemLite.Models;
using MemLite.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LevelController : ControllerBase
    {
        private readonly ILevelService _levelService;
        private readonly IWordService _wordService;

        public LevelController(ILevelService levelService, IWordService wordService)
        {
            _levelService = levelService;
            _wordService = wordService;
        }

        // GET: api/level
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var levels = await _levelService.GetAllLevelsAsync();
            return Ok(levels);
        }

        // GET: api/level/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var level = await _levelService.GetLevelByIdAsync(id);
            if (level == null) return NotFound();
            return Ok(level);
        }

        // GET: api/level/bycourse/1
        [HttpGet("bycourse/{courseId}")]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            var levels = await _levelService.GetLevelsByCourseAsync(courseId);
            return Ok(levels);
        }

        // POST: api/level
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Level level)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _levelService.AddLevelAsync(level);
            return Ok(level);
        }

        // PUT: api/level/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Level level)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != level.LevelId) return BadRequest();

            await _levelService.UpdateLevelAsync(level);
            return Ok(level);
        }

        // DELETE: api/level/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _levelService.DeleteLevelAsync(id);
            return NoContent();
        }

        // POST: api/level/importcsv?levelId=5
        [HttpPost("importcsv/{levelId}")]
        public async Task<IActionResult> ImportCsv(int levelId)
        {
            var file = Request.Form.Files.FirstOrDefault();
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var records = csv.GetRecords<WordCsvModel>().ToList();

            foreach (var record in records)
            {
                var word = new Word
                {
                    LevelId = levelId,
                    Text = record.Text,
                    Meaning = record.Meaning,
                    Example = record.Example,
                    AudioUrl = record.AudioUrl,
                    ImageUrl = record.ImageUrl
                };

                await _wordService.AddWordAsync(word);
            }

            return Ok(new { Count = records.Count });
        }

        // GET: api/level/words/5
        [HttpGet("words/{levelId}")]
        public async Task<IActionResult> GetWords(int levelId)
        {
            var words = await _wordService.GetWordsByLevelAsync(levelId);
            return Ok(words);
        }

        // CSV model
        public class WordCsvModel
        {
            public string Text { get; set; }
            public string Meaning { get; set; }
            public string Example { get; set; }
            public string AudioUrl { get; set; }
            public string ImageUrl { get; set; }
        }
    }
}
using MemLite.Models;
using MemLite.Services;
using System.Formats.Asn1;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WordController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public WordController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet("bylevel/{levelId}")]
        public async Task<IActionResult> GetByLevel(int levelId)
        {
            var words = await _courseService.GetWordsByLevelAsync(levelId);
            return Ok(words);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Word word)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            // Add Word via CourseService or WordService
            return Ok(word);
        }

        // Import CSV: POST api/word/import?levelId=1
        [HttpPost("import")]
        public async Task<IActionResult> ImportCsv(int levelId)
        {
            var file = Request.Form.Files[0];
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var records = csv.GetRecords<WordCsvModel>();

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
                // Add word via CourseService / WordService
            }

            return Ok(new { Count = records.Count() });
        }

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
using MemLite.Models;
using MemLite.Services;
using System.Formats.Asn1;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using CsvHelper;
using MemLite.ViewModels;

namespace MemLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiWordController : ControllerBase
    {
        private readonly IWordService _wordService;

        public ApiWordController(IWordService wordService)
        {
            _wordService = wordService;
        }

        // GET: api/word/bylevel/1
        [HttpGet("bylevel/{levelId}")]
        public async Task<IActionResult> GetByLevel(int levelId)
        {
            var words = await _wordService.GetWordsByLevelAsync(levelId);

            var dtoList = words.Select(w => new WordDto
            {
                WordId = w.WordId,
                LevelId = w.LevelId,
                Text = w.Text,
                Meaning = w.Meaning,
                Example = w.Example,
                AudioUrl = w.AudioUrl,
                ImageUrl = w.ImageUrl
            }).ToList();

            return Ok(dtoList);
        }

        // GET: api/word/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var word = await _wordService.GetWordByIdAsync(id);
            if (word == null) return NotFound();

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

            return Ok(dto);
        }

        // POST: api/word
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WordCreateDto input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var word = new Word
            {
                LevelId = input.LevelId,
                Text = input.Text,
                Meaning = input.Meaning,
                Example = input.Example,
                AudioUrl = input.AudioUrl,
                ImageUrl = input.ImageUrl
            };

            await _wordService.AddWordAsync(word);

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

            return CreatedAtAction(nameof(Get), new { id = dto.WordId }, dto);
        }

        // PUT: api/word/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WordUpdateDto input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var word = await _wordService.GetWordByIdAsync(id);
            if (word == null) return NotFound();

            word.Text = input.Text;
            word.Meaning = input.Meaning;
            word.Example = input.Example;
            word.AudioUrl = input.AudioUrl;
            word.ImageUrl = input.ImageUrl;

            await _wordService.UpdateWordAsync(word);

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

            return Ok(dto);
        }

        // DELETE: api/word/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var word = await _wordService.GetWordByIdAsync(id);
            if (word == null) return NotFound();

            await _wordService.DeleteWordAsync(id);
            return NoContent();
        }

        // POST: api/word/import?levelId=1
        [HttpPost("import")]
        public async Task<IActionResult> ImportCsv([FromQuery] int levelId)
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
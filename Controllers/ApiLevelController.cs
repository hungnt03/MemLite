using System.Formats.Asn1;
using System.Globalization;
using CsvHelper;
using MemLite.Models;
using MemLite.Services;
using MemLite.ViewModels;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiLevelController : ControllerBase
    {
        private readonly ILevelService _levelService;
        private readonly IWordService _wordService;

        public ApiLevelController(ILevelService levelService, IWordService wordService)
        {
            _levelService = levelService;
            _wordService = wordService;
        }

        // GET: api/level
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var levels = await _levelService.GetAllLevelsAsync();

            var dtoList = levels.Select(l => new LevelDto
            {
                LevelId = l.LevelId,
                CourseId = l.CourseId,
                LevelName = l.LevelName,
                SortOrder = l.SortOrder
            }).ToList();

            return Ok(dtoList);
        }

        // GET: api/level/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var level = await _levelService.GetLevelByIdAsync(id);
            if (level == null) return NotFound();

            var dto = new LevelDto
            {
                LevelId = level.LevelId,
                CourseId = level.CourseId,
                LevelName = level.LevelName,
                SortOrder = level.SortOrder
            };

            return Ok(dto);
        }

        // GET: api/level/bycourse/1
        [HttpGet("bycourse/{courseId}")]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            var levels = await _levelService.GetLevelsByCourseAsync(courseId);

            var dtoList = levels.Select(l => new LevelDto
            {
                LevelId = l.LevelId,
                CourseId = l.CourseId,
                LevelName = l.LevelName,
                SortOrder = l.SortOrder
            }).ToList();

            return Ok(dtoList);
        }

        // POST: api/level
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LevelCreateDto input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var level = new Level
            {
                CourseId = input.CourseId,
                LevelName = input.LevelName,
                SortOrder = input.SortOrder
            };

            await _levelService.AddLevelAsync(level);

            var dto = new LevelDto
            {
                LevelId = level.LevelId,
                CourseId = level.CourseId,
                LevelName = level.LevelName,
                SortOrder = level.SortOrder
            };

            return CreatedAtAction(nameof(Get), new { id = dto.LevelId }, dto);
        }

        // PUT: api/level/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LevelUpdateDto input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var level = await _levelService.GetLevelByIdAsync(id);
            if (level == null) return NotFound();

            level.LevelName = input.LevelName;
            level.SortOrder = input.SortOrder;

            await _levelService.UpdateLevelAsync(level);

            var dto = new LevelDto
            {
                LevelId = level.LevelId,
                CourseId = level.CourseId,
                LevelName = level.LevelName,
                SortOrder = level.SortOrder
            };

            return Ok(dto);
        }

        // DELETE: api/level/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var level = await _levelService.GetLevelByIdAsync(id);
            if (level == null) return NotFound();

            await _levelService.DeleteLevelAsync(id);
            return NoContent();
        }

        // POST: api/level/importcsv/5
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
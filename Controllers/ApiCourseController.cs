using MemLite.Models;
using MemLite.Services;
using MemLite.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiCourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public ApiCourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: api/course
        [HttpGet]
        public async Task<ActionResult<List<CourseDto>>> GetAll()
        {
            var courses = await _courseService.GetAllCoursesAsync();

            var dtoList = courses.Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description
            }).ToList();

            return Ok(dtoList);
        }

        // GET: api/course/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDto>> Get(int id)
        {
            var c = await _courseService.GetCourseByIdAsync(id);
            if (c == null) return NotFound();

            var dto = new CourseDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description
            };

            return Ok(dto);
        }

        // POST: api/course
        [HttpPost]
        public async Task<ActionResult<CourseDto>> Create([FromBody] CourseCreateDto input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var course = new Course
            {
                Title = input.Title,
                Description = input.Description
            };

            await _courseService.AddCourseAsync(course);

            var dto = new CourseDto
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description
            };

            return CreatedAtAction(nameof(Get), new { id = dto.CourseId }, dto);
        }

        // PUT: api/course/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CourseUpdateDto input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null) return NotFound();

            course.Title = input.Title;
            course.Description = input.Description;

            await _courseService.UpdateCourseAsync(course);

            var dto = new CourseDto
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description
            };

            return Ok(dto);
        }

        // DELETE: api/course/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null) return NotFound();

            await _courseService.DeleteCourseAsync(id);
            return NoContent();
        }
    }
}
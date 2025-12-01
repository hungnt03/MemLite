using MemLite.Models;
using MemLite.Services;
using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: api/course
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        // GET: api/course/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        // POST: api/course
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Course course)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _courseService.AddCourseAsync(course);
            return Ok(course);
        }

        // PUT: api/course/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Course course)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != course.CourseId) return BadRequest();

            await _courseService.UpdateCourseAsync(course);
            return Ok(course);
        }

        // DELETE: api/course/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _courseService.DeleteCourseAsync(id);
            return NoContent();
        }
    }
}
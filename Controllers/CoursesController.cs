using MemLite.Services;
using MemLite.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: /Course
        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetAllCoursesAsync();

            // Map to ViewModel
            var vmList = courses.Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description
            }).ToList();

            return View(vmList);
        }

        // GET: /Course/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null) return NotFound();

            var vm = new CourseDto
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description
            };

            return View(vm);
        }
    }
}
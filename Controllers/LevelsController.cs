using MemLite.Models;
using MemLite.Services;
using MemLite.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    public class LevelsController : Controller
    {
        private readonly ILevelService _levelService;
        private readonly ICourseService _courseService;

        public LevelsController(ILevelService levelService, ICourseService courseService)
        {
            _levelService = levelService;
            _courseService = courseService;
        }

        // GET: /Levels/Index?courseId=1
        public async Task<IActionResult> Index(int courseId)
        {
            ViewBag.Course = await _courseService.GetCourseByIdAsync(courseId);
            var levels = await _levelService.GetLevelsByCourseAsync(courseId);
            var model = levels.Select(l => new LevelDto
            {
                LevelId = l.LevelId,
                CourseId = l.CourseId,
                LevelName = l.LevelName,
                SortOrder = l.SortOrder
            }).ToList();
            return View(model);
        }

        // GET: /Levels/AddOrEdit?courseId=1&id=0
        public async Task<IActionResult> AddOrEdit(int courseId, int id = 0)
        {
            LevelDto model;

            if (id == 0)
            {
                // Create
                model = new LevelDto { CourseId = courseId };
                ViewBag.Action = "Create";
            }
            else
            {
                // Edit
                var level = await _levelService.GetLevelByIdAsync(id);
                if (level == null) return NotFound();

                model = new LevelDto
                {
                    LevelId = level.LevelId,
                    CourseId = level.CourseId,
                    LevelName = level.LevelName,
                    SortOrder = level.SortOrder
                };
                ViewBag.Action = "Edit";
            }

            return View(model);
        }

        // POST: /Levels/AddOrEdit
        [HttpPost]
        public async Task<IActionResult> AddOrEdit(LevelDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Action = model.LevelId == 0 ? "Create" : "Edit";
                return View(model);
            }

            if (model.LevelId == 0)
            {
                // Create
                await _levelService.AddLevelAsync(new Level
                {
                    CourseId = model.CourseId,
                    LevelName = model.LevelName,
                    SortOrder = model.SortOrder
                });
            }
            else
            {
                // Edit
                var level = await _levelService.GetLevelByIdAsync(model.LevelId);
                if (level == null) return NotFound();

                level.LevelName = model.LevelName;
                level.SortOrder = model.SortOrder;

                await _levelService.UpdateLevelAsync(level);
            }

            return RedirectToAction("Index", new { courseId = model.CourseId });
        }

        // POST: /Levels/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id, int courseId)
        {
            await _levelService.DeleteLevelAsync(id);
            return RedirectToAction("Index", new { courseId });
        }
    }
}
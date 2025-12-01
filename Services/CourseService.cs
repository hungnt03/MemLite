using MemLite.Models;
using MemLite.Repositories;

namespace MemLite.Services
{
    public class CourseService : ICourseService
    {
        private readonly IRepository<Course> _courseRepo;
        private readonly IRepository<Level> _levelRepo;
        private readonly IRepository<Word> _wordRepo;

        public CourseService(
            IRepository<Course> courseRepo,
            IRepository<Level> levelRepo,
            IRepository<Word> wordRepo)
        {
            _courseRepo = courseRepo;
            _levelRepo = levelRepo;
            _wordRepo = wordRepo;
        }

        public async Task AddCourseAsync(Course course)
        {
            await _courseRepo.AddAsync(course);
            await _courseRepo.SaveChangesAsync();
        }

        public async Task DeleteCourseAsync(int courseId)
        {
            var course = await _courseRepo.GetByIdAsync(courseId);
            if (course != null)
            {
                _courseRepo.Remove(course);
                await _courseRepo.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync() =>
            await _courseRepo.GetAllAsync();

        public async Task<Course> GetCourseByIdAsync(int courseId) =>
            await _courseRepo.GetByIdAsync(courseId);

        public async Task<IEnumerable<Level>> GetLevelsByCourseAsync(int courseId) =>
            await _levelRepo.FindAsync(l => l.CourseId == courseId);

        public async Task<IEnumerable<Word>> GetWordsByLevelAsync(int levelId) =>
            await _wordRepo.FindAsync(w => w.LevelId == levelId);

        public async Task UpdateCourseAsync(Course course)
        {
            _courseRepo.Update(course);
            await _courseRepo.SaveChangesAsync();
        }
    }

    public interface ICourseService
    {
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task<Course> GetCourseByIdAsync(int courseId);
        Task AddCourseAsync(Course course);
        Task UpdateCourseAsync(Course course);
        Task DeleteCourseAsync(int courseId);

        Task<IEnumerable<Level>> GetLevelsByCourseAsync(int courseId);
        Task<IEnumerable<Word>> GetWordsByLevelAsync(int levelId);
    }
}



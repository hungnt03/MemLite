using MemLite.Data;
using MemLite.Models;
using Microsoft.EntityFrameworkCore;

namespace MemLite.Services
{
    public class LevelService : ILevelService
    {
        private readonly ApplicationDbContext _context;

        public LevelService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Level>> GetAllLevelsAsync()
        {
            return await _context.Levels.Include(l => l.Course).ToListAsync();
        }

        public async Task<Level> GetLevelByIdAsync(int id)
        {
            return await _context.Levels.Include(l => l.Course)
                                        .FirstOrDefaultAsync(l => l.LevelId == id);
        }

        public async Task<List<Level>> GetLevelsByCourseAsync(int courseId)
        {
            return await _context.Levels.Where(l => l.CourseId == courseId)
                                        .ToListAsync();
        }

        public async Task AddLevelAsync(Level level)
        {
            await _context.Levels.AddAsync(level);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateLevelAsync(Level level)
        {
            _context.Levels.Update(level);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteLevelAsync(int id)
        {
            var level = await _context.Levels.FindAsync(id);
            if (level != null)
            {
                _context.Levels.Remove(level);
                await _context.SaveChangesAsync();
            }
        }
    }
    public interface ILevelService
    {
        Task<List<Level>> GetAllLevelsAsync();
        Task<Level> GetLevelByIdAsync(int id);
        Task<List<Level>> GetLevelsByCourseAsync(int courseId);
        Task AddLevelAsync(Level level);
        Task UpdateLevelAsync(Level level);
        Task DeleteLevelAsync(int id);
    }

}

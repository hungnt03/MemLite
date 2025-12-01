using MemLite.Data;
using MemLite.Models;
using Microsoft.EntityFrameworkCore;

namespace MemLite.Services
{
    public class WordService : IWordService
    {
        private readonly ApplicationDbContext _context;

        public WordService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Word>> GetWordsByLevelAsync(int levelId)
        {
            return await _context.Words
                                 .Where(w => w.LevelId == levelId)
                                 .ToListAsync();
        }

        public async Task<Word> GetWordByIdAsync(int id)
        {
            return await _context.Words.FirstOrDefaultAsync(w => w.WordId == id);
        }

        public async Task AddWordAsync(Word word)
        {
            await _context.Words.AddAsync(word);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateWordAsync(Word word)
        {
            _context.Words.Update(word);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteWordAsync(int id)
        {
            var word = await _context.Words.FindAsync(id);
            if (word != null)
            {
                _context.Words.Remove(word);
                await _context.SaveChangesAsync();
            }
        }
    }

    public interface IWordService
    {
        Task<List<Word>> GetWordsByLevelAsync(int levelId);
        Task<Word> GetWordByIdAsync(int id);
        Task AddWordAsync(Word word);
        Task UpdateWordAsync(Word word);
        Task DeleteWordAsync(int id);
    }
}

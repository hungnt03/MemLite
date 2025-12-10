using MemLite.Data;
using MemLite.Models;
using MemLite.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MemLite.Services
{
    public class WordService : IWordService
    {
        private readonly ApplicationDbContext _context;
        private readonly IRepository<Word> _wordRepository;
        private readonly IRepository<WordProgress> _progressRepository;

        public WordService(
            IRepository<Word> wordRepository,
            IRepository<WordProgress> progressRepository,
            ApplicationDbContext context)
        {
            _context = context;
            _wordRepository = wordRepository;
            _progressRepository = progressRepository;
        }

        // ============================================================
        // CRUD WORD
        // ============================================================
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

        // ============================================================
        // LẤY LIST TỪ CẦN ÔN HÔM NAY (dựa vào WordProgress)
        // ============================================================
        public async Task<List<Word>> GetWordsToReviewTodayAsync(int userId)
        {
            var today = DateTime.Today;

            var words = await _progressRepository.Query()
                .Include(p => p.Word)
                .Where(p => p.UserId == userId &&
                            p.NextReviewDate != null &&
                            p.NextReviewDate <= today)
                .Select(p => p.Word)
                .ToListAsync();

            return words;
        }

        // ============================================================
        // UPDATE SRS KHI NGƯỜI DÙNG TRẢ LỜI
        // ============================================================
        public async Task UpdateReviewResultAsync(int userId, int wordId, bool isCorrect)
        {
            var progress = (await _progressRepository.FindAsync(p =>
                p.UserId == userId && p.WordId == wordId)).FirstOrDefault();

            if (progress == null)
            {
                // Nếu chưa có thì tạo progress mới
                progress = new WordProgress
                {
                    UserId = userId,
                    WordId = wordId,
                    EaseFactor = 2.5,
                    IntervalDays = 0,
                    ReviewCount = 0,
                    LastReviewDate = DateTime.Today
                };
                await _progressRepository.AddAsync(progress);
            }

            // Thuật toán SM-2 rút gọn
            progress.ReviewCount++;

            if (isCorrect)
            {
                if (progress.ReviewCount == 1)
                    progress.IntervalDays = 1;
                else if (progress.ReviewCount == 2)
                    progress.IntervalDays = 3;
                else
                    progress.IntervalDays = (int)(progress.IntervalDays * progress.EaseFactor);

                progress.EaseFactor += 0.1;
            }
            else
            {
                progress.IntervalDays = 1;
                progress.EaseFactor -= 0.2;
                if (progress.EaseFactor < 1.3)
                    progress.EaseFactor = 1.3;
            }

            progress.LastReviewDate = DateTime.Today;
            progress.NextReviewDate = DateTime.Today.AddDays(progress.IntervalDays);

            _progressRepository.Update(progress);
            await _progressRepository.SaveChangesAsync();
        }
    }

    // ============================================================
    // INTERFACE
    // ============================================================
    public interface IWordService
    {
        Task<List<Word>> GetWordsByLevelAsync(int levelId);
        Task<Word> GetWordByIdAsync(int id);
        Task AddWordAsync(Word word);
        Task UpdateWordAsync(Word word);
        Task DeleteWordAsync(int id);

        Task<List<Word>> GetWordsToReviewTodayAsync(int userId);
        Task UpdateReviewResultAsync(int userId, int wordId, bool isCorrect);
    }
}

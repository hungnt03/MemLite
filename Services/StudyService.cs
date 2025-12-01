using MemLite.Models;
using MemLite.Repositories;

namespace MemLite.Services
{
    public class StudyService : IStudyService
    {
        private readonly IRepository<Word> _wordRepo;
        private readonly IRepository<WordProgress> _progressRepo;
        private readonly IRepository<ReviewLog> _logRepo;
        private readonly ISrsService _srsService;

        public StudyService(
            IRepository<Word> wordRepo,
            IRepository<WordProgress> progressRepo,
            IRepository<ReviewLog> logRepo,
            ISrsService srsService)
        {
            _wordRepo = wordRepo;
            _progressRepo = progressRepo;
            _logRepo = logRepo;
            _srsService = srsService;
        }

        // Lấy progress của từ
        public async Task<WordProgress> GetWordProgressAsync(int userId, int wordId)
        {
            var progressList = await _progressRepo.FindAsync(p => p.UserId == userId && p.WordId == wordId);
            return progressList.FirstOrDefault();
        }

        // Lấy các từ đến hạn review
        public async Task<IEnumerable<Word>> GetDueWordsAsync(int userId)
        {
            var now = DateTime.UtcNow;
            var progresses = await _progressRepo.FindAsync(p => p.UserId == userId && (p.NextReviewDate == null || p.NextReviewDate <= now));
            var wordIds = progresses.Select(p => p.WordId).ToList();
            var words = await _wordRepo.FindAsync(w => wordIds.Contains(w.WordId));
            return words;
        }

        // Review từ, cập nhật SRS
        public async Task ReviewWordAsync(int userId, int wordId, bool correct)
        {
            var progress = await GetWordProgressAsync(userId, wordId);
            if (progress == null)
            {
                progress = new WordProgress
                {
                    UserId = userId,
                    WordId = wordId,
                    IntervalDays = 0,
                    EaseFactor = 2.5,
                    ReviewCount = 0,
                    LastReviewDate = DateTime.UtcNow
                };
                await _progressRepo.AddAsync(progress);
            }

            // Cập nhật SRS
            int quality = correct ? 5 : 2; // đơn giản: 5=đúng, 2=sai
            var srs = _srsService.UpdateSrs(progress.IntervalDays, progress.EaseFactor, progress.ReviewCount, quality);

            progress.IntervalDays = srs.intervalDays;
            progress.EaseFactor = srs.easeFactor;
            progress.ReviewCount = srs.reviewCount;
            progress.NextReviewDate = srs.nextReviewDate;
            progress.LastReviewDate = DateTime.UtcNow;

            _progressRepo.Update(progress);
            await _progressRepo.SaveChangesAsync();

            // Log
            var log = new ReviewLog
            {
                UserId = userId,
                WordId = wordId,
                ReviewDate = DateTime.UtcNow,
                Result = correct
            };
            await _logRepo.AddAsync(log);
            await _logRepo.SaveChangesAsync();
        }
    }

    public interface IStudyService
    {
        Task<WordProgress> GetWordProgressAsync(int userId, int wordId);
        Task<IEnumerable<Word>> GetDueWordsAsync(int userId);
        Task ReviewWordAsync(int userId, int wordId, bool correct);
    }
}

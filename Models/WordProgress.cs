using System.ComponentModel.DataAnnotations;

namespace MemLite.Models
{
    public class WordProgress
    {
        [Key]
        public int ProgressId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int WordId { get; set; }

        public DateTime? LastReviewDate { get; set; }
        public DateTime? NextReviewDate { get; set; }

        public int IntervalDays { get; set; } = 0;
        public double EaseFactor { get; set; } = 2.5;
        public int ReviewCount { get; set; } = 0;

        // Navigation
        public User User { get; set; }
        public Word Word { get; set; }
    }
}

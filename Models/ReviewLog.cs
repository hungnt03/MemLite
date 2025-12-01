using System.ComponentModel.DataAnnotations;

namespace MemLite.Models
{
    public class ReviewLog
    {
        [Key]
        public int LogId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int WordId { get; set; }

        public DateTime ReviewDate { get; set; } = DateTime.UtcNow;

        // true = correct, false = incorrect
        public bool Result { get; set; }

        // Navigation
        public User User { get; set; }
        public Word Word { get; set; }
    }
}

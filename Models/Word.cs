using System.ComponentModel.DataAnnotations;

namespace MemLite.Models
{
    public class Word
    {
        [Key]
        public int WordId { get; set; }

        [Required]
        public int LevelId { get; set; }

        [Required, MaxLength(200)]
        public string Text { get; set; }       // Từ vựng

        [Required, MaxLength(500)]
        public string Meaning { get; set; }    // Nghĩa

        [MaxLength(1000)]
        public string Example { get; set; }

        [MaxLength(500)]
        public string AudioUrl { get; set; }

        [MaxLength(500)]
        public string ImageUrl { get; set; }

        // Navigation
        public Level Level { get; set; }
        public ICollection<WordProgress> WordProgresses { get; set; }
        public ICollection<ReviewLog> ReviewLogs { get; set; }
    }
}

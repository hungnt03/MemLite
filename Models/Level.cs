using System.ComponentModel.DataAnnotations;

namespace MemLite.Models
{
    public class Level
    {
        [Key]
        public int LevelId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required, MaxLength(200)]
        public string LevelName { get; set; }

        public int SortOrder { get; set; } = 0;

        // Navigation
        public Course Course { get; set; }
        public ICollection<Word> Words { get; set; }
    }
}

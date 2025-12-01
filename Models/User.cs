using System.ComponentModel.DataAnnotations;

namespace MemLite.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; }

        [Required, MaxLength(200)]
        public string PasswordHash { get; set; }

        [MaxLength(100)]
        public string DisplayName { get; set; }

        // Navigation
        public ICollection<WordProgress> WordProgresses { get; set; }
        public ICollection<ReviewLog> ReviewLogs { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace MemLite.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(50)]
        public string UserName { get; set; }

        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; } = true;

        [MaxLength(100)]
        public string DisplayName { get; set; }

        // Navigation
        public ICollection<WordProgress> WordProgresses { get; set; }
        public ICollection<ReviewLog> ReviewLogs { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using MemLite.Models;

namespace MemLite.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Level> Levels { get; set; }
        public DbSet<Word> Words { get; set; }
        public DbSet<WordProgress> WordProgresses { get; set; }
        public DbSet<ReviewLog> ReviewLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WordProgress>()
                .HasIndex(wp => new { wp.UserId, wp.WordId })
                .IsUnique();

            // ------------------------
            // Course -> Levels
            modelBuilder.Entity<Level>()
                .HasOne(l => l.Course)
                .WithMany(c => c.Levels)
                .HasForeignKey(l => l.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Level -> Words
            modelBuilder.Entity<Word>()
                .HasOne(w => w.Level)
                .WithMany(l => l.Words)
                .HasForeignKey(w => w.LevelId)
                .OnDelete(DeleteBehavior.Cascade);

            // WordProgress -> Word
            modelBuilder.Entity<WordProgress>()
                .HasOne(wp => wp.Word)
                .WithMany(w => w.WordProgresses)
                .HasForeignKey(wp => wp.WordId)
                .OnDelete(DeleteBehavior.Cascade);

            // WordProgress -> User
            modelBuilder.Entity<WordProgress>()
                .HasOne(wp => wp.User)
                .WithMany()
                .HasForeignKey(wp => wp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ReviewLog -> Word
            modelBuilder.Entity<ReviewLog>()
                .HasOne(rl => rl.Word)
                .WithMany()
                .HasForeignKey(rl => rl.WordId)
                .OnDelete(DeleteBehavior.Cascade);

            // ReviewLog -> User
            modelBuilder.Entity<ReviewLog>()
                .HasOne(rl => rl.User)
                .WithMany()
                .HasForeignKey(rl => rl.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

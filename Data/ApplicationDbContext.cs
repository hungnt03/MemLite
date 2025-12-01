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

            // WordProgress
            modelBuilder.Entity<WordProgress>()
                .HasOne(wp => wp.User)
                .WithMany(u => u.WordProgresses)   // nếu User có navigation property
                .HasForeignKey(wp => wp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WordProgress>()
                .HasOne(wp => wp.Word)
                .WithMany(w => w.WordProgresses)
                .HasForeignKey(wp => wp.WordId)
                .OnDelete(DeleteBehavior.Cascade);

            // ReviewLog
            modelBuilder.Entity<ReviewLog>()
                .HasOne(rl => rl.User)
                .WithMany(u => u.ReviewLogs)   // nếu User có navigation property
                .HasForeignKey(rl => rl.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReviewLog>()
                .HasOne(rl => rl.Word)
                .WithMany(w => w.ReviewLogs)
                .HasForeignKey(rl => rl.WordId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

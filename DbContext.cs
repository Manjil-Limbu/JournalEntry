using Microsoft.EntityFrameworkCore;
using JournalEntry.Models;

namespace JournalEntry.Data
{
    public class JournalDbContext : DbContext
    {
        public DbSet<Models.JournalEntry> JournalEntries { get; set; }

        public JournalDbContext(DbContextOptions<JournalDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Fallback for design-time migrations
                optionsBuilder.UseSqlite("Data Source=journal.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure JournalEntry
            modelBuilder.Entity<Models.JournalEntry>(entity =>
            {121
                entity.HasIndex(e => e.Date).IsUnique();
                entity.Property(e => e.Date).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("datetime('now')");
            });
        }
    }
}

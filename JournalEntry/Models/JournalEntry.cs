using System.ComponentModel.DataAnnotations;

namespace JournalEntry.Models
{
    public class JournalEntryModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string PrimaryMood { get; set; } = string.Empty;

        public string? SecondaryMoods { get; set; }

        public string? Category { get; set; }

        public string? Tags { get; set; }

        public int WordCount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}

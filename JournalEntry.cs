using SQLite;

namespace JournalEntry.Models
{
    public class JournalEntryModel  
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime EntryDate { get; set; } = DateTime.Now.Date;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public string PrimaryMood { get; set; } = string.Empty;

        public string? SecondaryMood1 { get; set; }

        public string? SecondaryMood2 { get; set; }

        public string? Category { get; set; }

        public string? Tags { get; set; }

        public int UserId { get; set; }

        public int WordCount { get; set; }

        [Ignore]
        public List<string> TagList
        {
            get => string.IsNullOrEmpty(Tags)
                ? new List<string>()
                : Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
            set => Tags = string.Join(",", value);
        }
    }
}

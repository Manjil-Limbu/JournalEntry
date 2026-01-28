using SQLite;

namespace JournalEntry.Models
{
    public class Tag
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public bool IsPrebuilt { get; set; }

        public int UsageCount { get; set; } = 0;
    }
}


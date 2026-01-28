using SQLite;

namespace Journal_Entry_management.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int CurrentStreak { get; set; } = 0;

        public int LongestStreak { get; set; } = 0;
    }
}


using SQLite;
using JournalEntry.Models;

namespace JournalEntry.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private readonly string _dbPath;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "journalentry.db");
        }

        private async Task InitAsync()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(_dbPath);

            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<JournalEntryModel>();
            await _database.CreateTableAsync<Mood>();
            await _database.CreateTableAsync<Tag>();
            await _database.CreateTableAsync<Category>();

            await SeedDataAsync();
        }

        private async Task SeedDataAsync()
        {
            var moodCount = await _database!.Table<Mood>().CountAsync();
            if (moodCount == 0)
            {
                var moods = new List<Mood>
                {
                    new Mood { Name = "Happy", Category = "Positive" },
                    new Mood { Name = "Excited", Category = "Positive" },
                    new Mood { Name = "Relaxed", Category = "Positive" },
                    new Mood { Name = "Grateful", Category = "Positive" },
                    new Mood { Name = "Confident", Category = "Positive" },
                    new Mood { Name = "Calm", Category = "Neutral" },
                    new Mood { Name = "Thoughtful", Category = "Neutral" },
                    new Mood { Name = "Curious", Category = "Neutral" },
                    new Mood { Name = "Bored", Category = "Neutral" },
                    new Mood { Name = "Tired", Category = "Neutral" },
                    new Mood { Name = "Sad", Category = "Negative" },
                    new Mood { Name = "Angry", Category = "Negative" },
                    new Mood { Name = "Stressed", Category = "Negative" },
                    new Mood { Name = "Lonely", Category = "Negative" },
                    new Mood { Name = "Anxious", Category = "Negative" }
                };
                await _database.InsertAllAsync(moods);
            }
        }

        // CRUD Operations for Journal Entries
        public async Task<int> CreateJournalEntryAsync(JournalEntryModel entry)
        {
            await InitAsync();
            entry.CreatedAt = DateTime.Now;
            entry.UpdatedAt = DateTime.Now;
            entry.WordCount = CountWords(entry.Content);
            return await _database!.InsertAsync(entry);
        }

        public async Task<List<JournalEntryModel>> GetAllJournalEntriesAsync(int userId)
        {
            await InitAsync();
            return await _database!.Table<JournalEntryModel>()
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.EntryDate)
                .ToListAsync();
        }

        public async Task<JournalEntryModel?> GetJournalEntryByIdAsync(int id)
        {
            await InitAsync();
            return await _database!.Table<JournalEntryModel>()
                .Where(e => e.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> UpdateJournalEntryAsync(JournalEntryModel entry)
        {
            await InitAsync();
            entry.UpdatedAt = DateTime.Now;
            entry.WordCount = CountWords(entry.Content);
            return await _database!.UpdateAsync(entry);
        }

        public async Task<int> DeleteJournalEntryAsync(int id)
        {
            await InitAsync();
            var entry = await GetJournalEntryByIdAsync(id);
            if (entry != null)
                return await _database!.DeleteAsync(entry);
            return 0;
        }

        // User Operations
        public async Task<int> CreateUserAsync(User user)
        {
            await InitAsync();
            return await _database!.InsertAsync(user);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            await InitAsync();
            return await _database!.Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();
        }

        // Helper method
        private int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;
            return text.Split(new[] { ' ', '\t', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}


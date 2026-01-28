using SQLite;
using JournalEntry.Models;

namespace JournalEntry.Data
{
    public class AppDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public AppDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<User>().Wait();
        }

        public SQLiteAsyncConnection GetConnection()
        {
            return _database;
        }
    }
}

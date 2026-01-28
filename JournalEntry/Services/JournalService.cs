using JournalEntry.Data;
using JournalEntry.Models;
using Microsoft.EntityFrameworkCore;

namespace JournalEntry.Services
{
    public class JournalService
    {
        private readonly JournalDbContext _context;

        public JournalService(JournalDbContext context)
        {
            _context = context;
        }

        public async Task<List<JournalEntryModel>> GetAllEntriesAsync()
        {
            return await _context.JournalEntries
                .OrderByDescending(e => e.Date)
                .ToListAsync();
        }

        public async Task<JournalEntryModel?> GetEntryByDateAsync(DateTime date)
        {
            return await _context.JournalEntries
                .FirstOrDefaultAsync(e => e.Date.Date == date.Date);
        }

        public async Task<JournalEntryModel?> GetEntryByIdAsync(int id)
        {
            return await _context.JournalEntries.FindAsync(id);
        }

        public async Task<List<JournalEntryModel>> GetEntriesByMonthAsync(int year, int month)
        {
            return await _context.JournalEntries
                .Where(e => e.Date.Year == year && e.Date.Month == month)
                .OrderBy(e => e.Date)
                .ToListAsync();
        }

        public async Task<JournalEntryModel> CreateEntryAsync(JournalEntryModel entry)
        {
            _context.JournalEntries.Add(entry);
            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task<JournalEntryModel> UpdateEntryAsync(JournalEntryModel entry)
        {
            var existing = await _context.JournalEntries.FindAsync(entry.Id);
            if (existing == null)
                throw new Exception("Entry not found.");

            existing.Date = entry.Date;
            existing.Title = entry.Title;
            existing.Content = entry.Content;
            existing.PrimaryMood = entry.PrimaryMood;
            existing.SecondaryMoods = entry.SecondaryMoods;
            existing.Category = entry.Category;
            existing.Tags = entry.Tags;
            existing.WordCount = entry.WordCount;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return existing;
        }


        public async Task DeleteEntryAsync(int id)
        {
            var entry = await _context.JournalEntries.FindAsync(id);
            if (entry != null)
            {
                _context.JournalEntries.Remove(entry);
                await _context.SaveChangesAsync();
            }
        }
    }
}

using Microsoft.Extensions.Logging;
using JournalEntry.Services;
using JournalEntry.Data;
using Microsoft.EntityFrameworkCore;

namespace JournalEntry
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Add Blazor WebView
            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // Get database path
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");

            // Register Entity Framework DbContext for journal entries
            builder.Services.AddDbContext<JournalDbContext>(options =>
                options.UseSqlite($"Filename={dbPath}"));

            // Register SQLite database for users (AppDatabase)
            string userDbPath = Path.Combine(FileSystem.AppDataDirectory, "users.db");
            builder.Services.AddSingleton(new AppDatabase(userDbPath));

            // Register your services
            builder.Services.AddScoped<JournalService>();
            builder.Services.AddScoped<AuthenticationService>();
            builder.Services.AddSingleton<PdfService>();


            return builder.Build();
        }
    }
}

using SQLite;
using System.Security.Cryptography;
using System.Text;
using JournalEntry.Models;
using JournalEntry.Data;
using Microsoft.Maui.Storage;

namespace JournalEntry.Services
{
    public class AuthenticationService
    {
        private const string AUTH_TOKEN_KEY = "auth_token";
        private const string USER_ID_KEY = "user_id";
        private const string USERNAME_KEY = "username";
        private readonly SQLiteAsyncConnection _database;

        public AuthenticationService(AppDatabase appDatabase)
        {
            _database = appDatabase.GetConnection();
        }

        // Hash password using SHA256
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Check if any user exists (for first-time setup)
        public async Task<bool> HasAnyUserAsync()
        {
            try
            {
                var count = await _database.Table<User>().CountAsync();
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        // Register new user
        public async Task<(bool Success, string Message)> RegisterAsync(string username, string password)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(username))
                {
                    return (false, "Username cannot be empty");
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    return (false, "Password cannot be empty");
                }

                if (username.Length < 3)
                {
                    return (false, "Username must be at least 3 characters long");
                }

                if (password.Length < 4)
                {
                    return (false, "Password must be at least 4 characters long");
                }

                // Check if username already exists
                var existingUser = await _database.Table<User>()
                    .Where(u => u.Username == username)
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    return (false, "Username already exists");
                }

                var user = new User
                {
                    Username = username,
                    PasswordHash = HashPassword(password),
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                await _database.InsertAsync(user);
                return (true, "Registration successful");
            }
            catch (Exception ex)
            {
                return (false, $"Registration failed: {ex.Message}");
            }
        }

        // Login user
        public async Task<(bool Success, string Message)> LoginAsync(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    return (false, "Username and password are required");
                }

                string passwordHash = HashPassword(password);

                var user = await _database.Table<User>()
                    .Where(u => u.Username == username && u.PasswordHash == passwordHash && u.IsActive)
                    .FirstOrDefaultAsync();

                if (user != null)
                {
                    // Update last login
                    user.LastLogin = DateTime.Now;
                    await _database.UpdateAsync(user);

                    // Store authentication token securely
                    await SecureStorage.SetAsync(AUTH_TOKEN_KEY, Guid.NewGuid().ToString());
                    await SecureStorage.SetAsync(USER_ID_KEY, user.Id.ToString());
                    await SecureStorage.SetAsync(USERNAME_KEY, user.Username);

                    return (true, "Login successful");
                }

                return (false, "Invalid username or password");
            }
            catch (Exception ex)
            {
                return (false, $"Login failed: {ex.Message}");
            }
        }

        // Check if user is authenticated
        public async Task<bool> IsAuthenticatedAsync()
        {
            try
            {
                var token = await SecureStorage.GetAsync(AUTH_TOKEN_KEY);
                return !string.IsNullOrEmpty(token);
            }
            catch
            {
                return false;
            }
        }

        // Get current user ID
        public async Task<int?> GetCurrentUserIdAsync()
        {
            try
            {
                var userIdString = await SecureStorage.GetAsync(USER_ID_KEY);
                if (int.TryParse(userIdString, out int userId))
                {
                    return userId;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Get current username
        public async Task<User?> GetCurrentUserAsync()  // Changed from Task<User> to Task<User?>
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                if (userId.HasValue)
                {
                    return await _database.Table<User>()
                        .Where(u => u.Id == userId.Value)
                        .FirstOrDefaultAsync();
                }
                return null;  // Now this is valid
            }
            catch
            {
                return null;  // Now this is valid
            }
        }

        // Logout user
        public Task LogoutAsync()  // Changed from 'public async Task'
        {
            try
            {
                SecureStorage.Remove(AUTH_TOKEN_KEY);
                SecureStorage.Remove(USER_ID_KEY);
                SecureStorage.Remove(USERNAME_KEY);

                return Task.CompletedTask;  // Return completed task instead of void
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                Console.WriteLine($"Logout error: {ex.Message}");
                return Task.CompletedTask;  // Return completed task
            }
        }

        // Change password
        public async Task<(bool Success, string Message)> ChangePasswordAsync(string oldPassword, string newPassword)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                if (!userId.HasValue)
                {
                    return (false, "User not authenticated");
                }

                string oldPasswordHash = HashPassword(oldPassword);

                var user = await _database.Table<User>()
                    .Where(u => u.Id == userId.Value && u.PasswordHash == oldPasswordHash)
                    .FirstOrDefaultAsync();

                if (user != null)
                {
                    if (newPassword.Length < 4)
                    {
                        return (false, "New password must be at least 4 characters long");
                    }

                    user.PasswordHash = HashPassword(newPassword);
                    await _database.UpdateAsync(user);
                    return (true, "Password changed successfully");
                }

                return (false, "Current password is incorrect");
            }
            catch (Exception ex)
            {
                return (false, $"Password change failed: {ex.Message}");
            }
        }

        // Delete account
        public async Task<(bool Success, string Message)> DeleteAccountAsync(string password)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                if (!userId.HasValue)
                {
                    return (false, "User not authenticated");
                }

                string passwordHash = HashPassword(password);

                var user = await _database.Table<User>()
                    .Where(u => u.Id == userId.Value && u.PasswordHash == passwordHash)
                    .FirstOrDefaultAsync();

                if (user != null)
                {
                    await _database.DeleteAsync(user);
                    await LogoutAsync();
                    return (true, "Account deleted successfully");
                }

                return (false, "Password is incorrect");
            }
            catch (Exception ex)
            {
                return (false, $"Account deletion failed: {ex.Message}");
            }
        }
    }
}

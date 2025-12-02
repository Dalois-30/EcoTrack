using EcoTrack.Data;
using EcoTrack.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EcoTrack.Services;

public class AuthService
{
    private readonly EcoTrackContext _context;
    private User? _currentUser;

    public AuthService(EcoTrackContext context)
    {
        _context = context;
    }

    public User? CurrentUser => _currentUser;

    public async Task<(bool Success, string Message)> RegisterAsync(string email, string password, string fullName)
    {
        try
        {
            // Validate email format
            if (!IsValidEmail(email))
                return (false, "Format d'email invalide");

            // Validate password strength
            if (!IsStrongPassword(password))
                return (false, "Le mot de passe doit contenir au moins 8 caractères, 1 majuscule, 1 chiffre et 1 caractère spécial");

            // Check if user exists
            if (await _context.Users.AnyAsync(u => u.Email == email))
                return (false, "Cet email est déjà utilisé");

            // Hash password
            string passwordHash = HashPassword(password);

            // Create user
            var user = new User
            {
                Email = email,
                PasswordHash = passwordHash,
                FullName = fullName,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow,
                EmailVerified = true, // Simplified for v1.0
                Level = 1,
                ExperiencePoints = 0,
                CurrentStreak = 0,
                DailyGoal = 10.0
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _currentUser = user;
            await SaveUserSessionAsync(user.Id);

            return (true, "Inscription réussie");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de l'inscription: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> LoginAsync(string email, string password)
    {
        try
        {
            var user = await _context.Users
                .Include(u => u.Activities)
                .Include(u => u.UserBadges)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return (false, "Email ou mot de passe incorrect");

            if (!VerifyPassword(password, user.PasswordHash))
                return (false, "Email ou mot de passe incorrect");

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _currentUser = user;
            await SaveUserSessionAsync(user.Id);

            return (true, "Connexion réussie");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la connexion: {ex.Message}");
        }
    }

    public async Task<bool> RestoreSessionAsync()
    {
        try
        {
            var userId = await GetSavedUserIdAsync();
            if (userId.HasValue)
            {
                _currentUser = await _context.Users
                    .Include(u => u.Activities)
                    .Include(u => u.UserBadges)
                    .FirstOrDefaultAsync(u => u.Id == userId.Value);
                
                return _currentUser != null;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        _currentUser = null;
        await ClearUserSessionAsync();
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private bool IsStrongPassword(string password)
    {
        if (password.Length < 8)
            return false;

        bool hasUpper = password.Any(char.IsUpper);
        bool hasDigit = password.Any(char.IsDigit);
        bool hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

        return hasUpper && hasDigit && hasSpecial;
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password + "EcoTrackSalt2024");
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    private bool VerifyPassword(string password, string hash)
    {
        string computedHash = HashPassword(password);
        return computedHash == hash;
    }

    private async Task SaveUserSessionAsync(int userId)
    {
        await SecureStorage.SetAsync("user_id", userId.ToString());
    }

    private async Task<int?> GetSavedUserIdAsync()
    {
        var userIdStr = await SecureStorage.GetAsync("user_id");
        if (int.TryParse(userIdStr, out int userId))
            return userId;
        return null;
    }

    private async Task ClearUserSessionAsync()
    {
        SecureStorage.Remove("user_id");
        await Task.CompletedTask;
    }
}

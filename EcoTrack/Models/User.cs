using System.ComponentModel.DataAnnotations;

namespace EcoTrack.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime LastLoginAt { get; set; } = DateTime.UtcNow;

    public bool EmailVerified { get; set; } = false;

    public string? ProfilePicture { get; set; }

    public int Level { get; set; } = 1;

    public int ExperiencePoints { get; set; } = 0;

    public int CurrentStreak { get; set; } = 0;

    public DateTime? LastActivityDate { get; set; }

    public double DailyGoal { get; set; } = 10.0; // kg CO2

    // Navigation properties
    public List<Activity> Activities { get; set; } = new();
    public List<UserBadge> UserBadges { get; set; } = new();
    public List<UserChallenge> UserChallenges { get; set; } = new();
}

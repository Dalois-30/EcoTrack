using System.ComponentModel.DataAnnotations;

namespace EcoTrack.Models;

public class Badge
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string IconName { get; set; } = string.Empty;

    public BadgeCategory Category { get; set; }

    public int XpReward { get; set; } = 100;

    public string Condition { get; set; } = string.Empty;

    // Navigation
    public List<UserBadge> UserBadges { get; set; } = new();
}

public enum BadgeCategory
{
    Demarrage,
    Performance,
    Special,
    Communautaire
}

public class UserBadge
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int BadgeId { get; set; }
    public Badge Badge { get; set; } = null!;

    public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;
}

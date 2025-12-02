using System.ComponentModel.DataAnnotations;

namespace EcoTrack.Models;

public class Recommendation
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ActivityCategory Category { get; set; }

    public double PotentialImpact { get; set; } // kg CO2 saved

    public DifficultyLevel Difficulty { get; set; }

    public string? ActionSteps { get; set; }

    public bool IsGeneric { get; set; } = true;

    // Navigation
    public List<UserRecommendation> UserRecommendations { get; set; } = new();
}

public enum DifficultyLevel
{
    Facile,
    Moyen,
    Difficile
}

public class UserRecommendation
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int RecommendationId { get; set; }
    public Recommendation Recommendation { get; set; } = null!;

    public RecommendationStatus Status { get; set; } = RecommendationStatus.New;

    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    public DateTime? AppliedAt { get; set; }

    public int? Rating { get; set; }
}

public enum RecommendationStatus
{
    New,
    Applied,
    Dismissed,
    Later
}

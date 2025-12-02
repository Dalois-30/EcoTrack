using System.ComponentModel.DataAnnotations;

namespace EcoTrack.Models;

public class Challenge
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ChallengeCategory Category { get; set; }

    public int TargetValue { get; set; }

    public int XpReward { get; set; } = 50;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public List<UserChallenge> UserChallenges { get; set; } = new();
}

public enum ChallengeCategory
{
    Transport,
    Alimentation,
    Energie,
    Dechets,
    General
}

public class UserChallenge
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ChallengeId { get; set; }
    public Challenge Challenge { get; set; } = null!;

    public int CurrentProgress { get; set; } = 0;

    public bool IsCompleted { get; set; } = false;

    public DateTime? CompletedAt { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

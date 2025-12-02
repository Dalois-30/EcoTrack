using EcoTrack.Data;
using EcoTrack.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Services;

public class GamificationService
{
    private readonly EcoTrackContext _context;

    public GamificationService(EcoTrackContext context)
    {
        _context = context;
    }

    public async Task AwardExperienceAsync(int userId, int xp, string reason)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return;

        user.ExperiencePoints += xp;
        
        // Check for level up
        int newLevel = CalculateLevel(user.ExperiencePoints);
        if (newLevel > user.Level)
        {
            user.Level = newLevel;
            // Could trigger notification here
        }

        await _context.SaveChangesAsync();
    }

    public async Task CheckBadgeProgressAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.Activities)
            .Include(u => u.UserBadges)
            .ThenInclude(ub => ub.Badge)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return;

        var allBadges = await _context.Badges.ToListAsync();
        var unlockedBadgeIds = user.UserBadges.Select(ub => ub.BadgeId).ToHashSet();

        foreach (var badge in allBadges)
        {
            if (unlockedBadgeIds.Contains(badge.Id))
                continue;

            bool unlocked = badge.Id switch
            {
                1 => user.Activities.Count >= 1, // Premier Pas
                2 => user.CurrentStreak >= 7, // Semaine Verte
                3 => user.CurrentStreak >= 30, // Éco-Guerrier
                4 => user.Activities.Count >= 100, // Centenaire
                7 => user.Activities.Count(a => a.Category == ActivityCategory.Transport && 
                     (a.Type == ActivityType.Bus || a.Type == ActivityType.Velo || a.Type == ActivityType.Marche)) >= 30, // Champion Transport
                8 => user.Activities.Count(a => a.Category == ActivityCategory.Alimentation && 
                     (a.Type == ActivityType.Vegetarien || a.Type == ActivityType.Vegan)) >= 30, // Végétarien du Mois
                _ => false
            };

            if (unlocked)
            {
                await UnlockBadgeAsync(userId, badge.Id);
            }
        }
    }

    public async Task<UserBadge?> UnlockBadgeAsync(int userId, int badgeId)
    {
        // Check if already unlocked
        var existing = await _context.UserBadges
            .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BadgeId == badgeId);

        if (existing != null)
            return null;

        var badge = await _context.Badges.FindAsync(badgeId);
        if (badge == null)
            return null;

        var userBadge = new UserBadge
        {
            UserId = userId,
            BadgeId = badgeId,
            UnlockedAt = DateTime.UtcNow
        };

        _context.UserBadges.Add(userBadge);
        
        // Award XP
        await AwardExperienceAsync(userId, badge.XpReward, $"Badge: {badge.Name}");
        
        await _context.SaveChangesAsync();

        return userBadge;
    }

    public async Task<List<Challenge>> GetActiveChallengesAsync()
    {
        return await _context.Challenges
            .Where(c => c.IsActive && c.EndDate > DateTime.UtcNow)
            .ToListAsync();
    }

    public async Task<List<UserChallenge>> GetUserChallengesAsync(int userId)
    {
        return await _context.UserChallenges
            .Include(uc => uc.Challenge)
            .Where(uc => uc.UserId == userId && !uc.IsCompleted)
            .ToListAsync();
    }

    public async Task<UserChallenge> JoinChallengeAsync(int userId, int challengeId)
    {
        // Check if already joined
        var existing = await _context.UserChallenges
            .FirstOrDefaultAsync(uc => uc.UserId == userId && uc.ChallengeId == challengeId);

        if (existing != null)
            return existing;

        var userChallenge = new UserChallenge
        {
            UserId = userId,
            ChallengeId = challengeId,
            CurrentProgress = 0,
            IsCompleted = false,
            JoinedAt = DateTime.UtcNow
        };

        _context.UserChallenges.Add(userChallenge);
        await _context.SaveChangesAsync();

        return userChallenge;
    }

    public async Task UpdateChallengeProgressAsync(int userId, ActivityCategory category)
    {
        var challenges = await _context.UserChallenges
            .Include(uc => uc.Challenge)
            .Where(uc => uc.UserId == userId && 
                   !uc.IsCompleted && 
                   uc.Challenge.IsActive &&
                   uc.Challenge.Category == (ChallengeCategory)(int)category)
            .ToListAsync();

        foreach (var userChallenge in challenges)
        {
            userChallenge.CurrentProgress++;

            if (userChallenge.CurrentProgress >= userChallenge.Challenge.TargetValue)
            {
                userChallenge.IsCompleted = true;
                userChallenge.CompletedAt = DateTime.UtcNow;
                
                // Award XP
                await AwardExperienceAsync(userId, userChallenge.Challenge.XpReward, 
                    $"Défi complété: {userChallenge.Challenge.Title}");
            }
        }

        await _context.SaveChangesAsync();
    }

    private int CalculateLevel(int xp)
    {
        if (xp < 100) return 1;
        if (xp < 300) return 2;
        if (xp < 600) return 3;
        if (xp < 1000) return 4;
        if (xp < 1500) return 5;
        if (xp < 2200) return 6;
        if (xp < 3000) return 7;
        if (xp < 4000) return 8;
        if (xp < 5500) return 9;
        return 10;
    }

    public int GetXpForNextLevel(int currentLevel)
    {
        return currentLevel switch
        {
            1 => 100,
            2 => 300,
            3 => 600,
            4 => 1000,
            5 => 1500,
            6 => 2200,
            7 => 3000,
            8 => 4000,
            9 => 5500,
            _ => 0
        };
    }
}

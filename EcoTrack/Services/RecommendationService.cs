using EcoTrack.Data;
using EcoTrack.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Services;

public class RecommendationService
{
    private readonly EcoTrackContext _context;
    private readonly CarbonCalculationService _carbonService;

    public RecommendationService(EcoTrackContext context, CarbonCalculationService carbonService)
    {
        _context = context;
        _carbonService = carbonService;
    }

    public async Task<List<Recommendation>> GetPersonalizedRecommendationsAsync(int userId, int count = 5)
    {
        var user = await _context.Users
            .Include(u => u.Activities)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return new List<Recommendation>();

        // Analyze user's activities from last 30 days
        var recentActivities = user.Activities
            .Where(a => a.CreatedAt >= DateTime.UtcNow.AddDays(-30))
            .ToList();

        var categoryBreakdown = _carbonService.GetCategoryBreakdown(recentActivities);

        // Get existing user recommendations to avoid repetition
        var existingRecommendationIds = await _context.UserRecommendations
            .Where(ur => ur.UserId == userId && 
                   ur.ReceivedAt >= DateTime.UtcNow.AddDays(-90))
            .Select(ur => ur.RecommendationId)
            .ToListAsync();

        // Find highest impact categories
        var priorityCategories = categoryBreakdown
            .OrderByDescending(kvp => kvp.Value)
            .Take(2)
            .Select(kvp => kvp.Key)
            .ToList();

        // Get recommendations for priority categories
        var recommendations = await _context.Recommendations
            .Where(r => !existingRecommendationIds.Contains(r.Id) &&
                       priorityCategories.Contains(r.Category))
            .OrderByDescending(r => r.PotentialImpact)
            .Take(count)
            .ToListAsync();

        // If not enough, add generic ones
        if (recommendations.Count < count)
        {
            var additional = await _context.Recommendations
                .Where(r => !existingRecommendationIds.Contains(r.Id) &&
                           !recommendations.Select(rec => rec.Id).Contains(r.Id))
                .OrderByDescending(r => r.PotentialImpact)
                .Take(count - recommendations.Count)
                .ToListAsync();

            recommendations.AddRange(additional);
        }

        // Create UserRecommendation entries
        foreach (var rec in recommendations)
        {
            var userRec = new UserRecommendation
            {
                UserId = userId,
                RecommendationId = rec.Id,
                Status = RecommendationStatus.New,
                ReceivedAt = DateTime.UtcNow
            };
            _context.UserRecommendations.Add(userRec);
        }

        await _context.SaveChangesAsync();

        return recommendations;
    }

    public async Task<List<UserRecommendation>> GetUserRecommendationsAsync(int userId)
    {
        return await _context.UserRecommendations
            .Include(ur => ur.Recommendation)
            .Where(ur => ur.UserId == userId && ur.Status == RecommendationStatus.New)
            .OrderByDescending(ur => ur.ReceivedAt)
            .ToListAsync();
    }

    public async Task<bool> ApplyRecommendationAsync(int userId, int recommendationId)
    {
        var userRec = await _context.UserRecommendations
            .FirstOrDefaultAsync(ur => ur.UserId == userId && 
                                      ur.RecommendationId == recommendationId);

        if (userRec == null)
            return false;

        userRec.Status = RecommendationStatus.Applied;
        userRec.AppliedAt = DateTime.UtcNow;

        // Award XP
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.ExperiencePoints += 25;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DismissRecommendationAsync(int userId, int recommendationId)
    {
        var userRec = await _context.UserRecommendations
            .FirstOrDefaultAsync(ur => ur.UserId == userId && 
                                      ur.RecommendationId == recommendationId);

        if (userRec == null)
            return false;

        userRec.Status = RecommendationStatus.Dismissed;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PostponeRecommendationAsync(int userId, int recommendationId)
    {
        var userRec = await _context.UserRecommendations
            .FirstOrDefaultAsync(ur => ur.UserId == userId && 
                                      ur.RecommendationId == recommendationId);

        if (userRec == null)
            return false;

        userRec.Status = RecommendationStatus.Later;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RateRecommendationAsync(int userId, int recommendationId, int rating)
    {
        if (rating < 1 || rating > 5)
            return false;

        var userRec = await _context.UserRecommendations
            .FirstOrDefaultAsync(ur => ur.UserId == userId && 
                                      ur.RecommendationId == recommendationId);

        if (userRec == null)
            return false;

        userRec.Rating = rating;
        await _context.SaveChangesAsync();
        return true;
    }
}

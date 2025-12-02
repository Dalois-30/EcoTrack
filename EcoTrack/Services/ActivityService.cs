using EcoTrack.Data;
using EcoTrack.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Services;

public class ActivityService
{
    private readonly EcoTrackContext _context;
    private readonly CarbonCalculationService _carbonService;
    private readonly GamificationService _gamificationService;

    public ActivityService(
        EcoTrackContext context,
        CarbonCalculationService carbonService,
        GamificationService gamificationService)
    {
        _context = context;
        _carbonService = carbonService;
        _gamificationService = gamificationService;
    }

    public async Task<Activity> AddActivityAsync(
        int userId,
        ActivityCategory category,
        ActivityType type,
        double value,
        string? notes = null)
    {
        // Calculate carbon footprint
        var carbonFootprint = _carbonService.CalculateCarbonFootprint(type, value);

        var activity = new Activity
        {
            UserId = userId,
            Category = category,
            Type = type,
            Value = value,
            Unit = GetUnit(category),
            CarbonFootprint = carbonFootprint,
            CreatedAt = DateTime.UtcNow,
            Notes = notes,
            IsSynced = false
        };

        _context.Activities.Add(activity);
        await _context.SaveChangesAsync();

        // Award XP
        await _gamificationService.AwardExperienceAsync(userId, 10, "Activité enregistrée");

        // Check for badge unlocks
        await _gamificationService.CheckBadgeProgressAsync(userId);

        // Update streak
        await UpdateStreakAsync(userId);

        return activity;
    }

    public async Task<List<Activity>> GetUserActivitiesAsync(int userId, int days = 30)
    {
        var startDate = DateTime.UtcNow.AddDays(-days);
        return await _context.Activities
            .Where(a => a.UserId == userId && a.CreatedAt >= startDate)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Activity>> GetTodayActivitiesAsync(int userId)
    {
        var today = DateTime.Today;
        return await _context.Activities
            .Where(a => a.UserId == userId && a.CreatedAt.Date == today)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Dictionary<ActivityCategory, double>> GetCategoryStatsAsync(int userId, int days = 7)
    {
        var activities = await GetUserActivitiesAsync(userId, days);
        return _carbonService.GetCategoryBreakdown(activities);
    }

    public async Task<bool> UpdateActivityAsync(int activityId, double newValue, string? newNotes = null)
    {
        var activity = await _context.Activities.FindAsync(activityId);
        if (activity == null)
            return false;

        // Check if within 24 hours
        if ((DateTime.UtcNow - activity.CreatedAt).TotalHours > 24)
            return false;

        activity.Value = newValue;
        activity.Notes = newNotes ?? activity.Notes;
        activity.CarbonFootprint = _carbonService.CalculateCarbonFootprint(activity.Type, newValue);
        activity.ModifiedAt = DateTime.UtcNow;
        activity.IsSynced = false;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteActivityAsync(int activityId, int userId)
    {
        var activity = await _context.Activities
            .FirstOrDefaultAsync(a => a.Id == activityId && a.UserId == userId);

        if (activity == null)
            return false;

        _context.Activities.Remove(activity);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task UpdateStreakAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return;

        var today = DateTime.Today;
        var yesterday = today.AddDays(-1);

        if (user.LastActivityDate?.Date == yesterday)
        {
            user.CurrentStreak++;
        }
        else if (user.LastActivityDate?.Date != today)
        {
            user.CurrentStreak = 1;
        }

        user.LastActivityDate = today;
        await _context.SaveChangesAsync();
    }

    private string GetUnit(ActivityCategory category)
    {
        return category switch
        {
            ActivityCategory.Transport => "km",
            ActivityCategory.Alimentation => "repas",
            ActivityCategory.Energie => "kWh",
            ActivityCategory.Dechets => "kg",
            _ => ""
        };
    }
}

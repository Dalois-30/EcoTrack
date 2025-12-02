using EcoTrack.Data;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Services;

public class DatabaseService
{
    private readonly EcoTrackContext _context;

    public DatabaseService(EcoTrackContext context)
    {
        _context = context;
    }

    public async Task InitializeDatabaseAsync()
    {
        try
        {
            await _context.Database.EnsureCreatedAsync();
            
            // Seed challenges if none exist
            if (!await _context.Challenges.AnyAsync())
            {
                await SeedChallengesAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
            throw;
        }
    }

    private async Task SeedChallengesAsync()
    {
        var startDate = DateTime.Today;
        var endDate = startDate.AddDays(7);

        var challenges = new[]
        {
            new Models.Challenge
            {
                Title = "Bus Challenge",
                Description = "Utiliser les transports en commun 5 fois cette semaine",
                Category = Models.ChallengeCategory.Transport,
                TargetValue = 5,
                XpReward = 50,
                StartDate = startDate,
                EndDate = endDate,
                IsActive = true
            },
            new Models.Challenge
            {
                Title = "Végé Week",
                Description = "Manger végétarien 4 jours cette semaine",
                Category = Models.ChallengeCategory.Alimentation,
                TargetValue = 4,
                XpReward = 50,
                StartDate = startDate,
                EndDate = endDate,
                IsActive = true
            },
            new Models.Challenge
            {
                Title = "Économie 10%",
                Description = "Réduire sa consommation d'énergie de 10%",
                Category = Models.ChallengeCategory.Energie,
                TargetValue = 10,
                XpReward = 50,
                StartDate = startDate,
                EndDate = endDate,
                IsActive = true
            }
        };

        await _context.Challenges.AddRangeAsync(challenges);
        await _context.SaveChangesAsync();
    }
}

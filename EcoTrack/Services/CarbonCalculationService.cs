using EcoTrack.Models;

namespace EcoTrack.Services;

public class CarbonCalculationService
{
    // Facteurs d'émission en kg CO2 par unité
    private readonly Dictionary<ActivityType, double> _emissionFactors = new()
    {
        // Transport (kg CO2 par km)
        { ActivityType.VoitureEssence, 0.25 },
        { ActivityType.VoitureDiesel, 0.23 },
        { ActivityType.VoitureElectrique, 0.05 },
        { ActivityType.VoitureHybride, 0.15 },
        { ActivityType.Moto, 0.15 },
        { ActivityType.Bus, 0.10 },
        { ActivityType.Velo, 0.0 },
        { ActivityType.Marche, 0.0 },

        // Alimentation (kg CO2 par repas)
        { ActivityType.ViandeRouge, 7.0 },
        { ActivityType.Volaille, 2.0 },
        { ActivityType.Poisson, 3.0 },
        { ActivityType.Vegetarien, 0.5 },
        { ActivityType.Vegan, 0.3 },

        // Energie (kg CO2 par kWh)
        { ActivityType.ElectriciteReseau, 0.4 },
        { ActivityType.ElectriciteSolaire, 0.05 },
        { ActivityType.GroupeElectrogene, 0.8 },
        { ActivityType.Climatisation, 0.6 },

        // Dechets (kg CO2 par kg)
        { ActivityType.DechetPlastique, 2.5 },
        { ActivityType.DechetOrganique, 0.5 },
        { ActivityType.DechetPapier, 1.0 },
        { ActivityType.DechetVerre, 0.8 },
        { ActivityType.DechetMetal, 3.0 },
        { ActivityType.DechetElectronique, 5.0 }
    };

    public double CalculateCarbonFootprint(ActivityType type, double value)
    {
        if (_emissionFactors.TryGetValue(type, out double factor))
        {
            return Math.Round(value * factor, 2);
        }
        return 0.0;
    }

    public double CalculateDailyTotal(List<Activity> activities)
    {
        return Math.Round(activities.Sum(a => a.CarbonFootprint), 2);
    }

    public double CalculateWeeklyAverage(List<Activity> activities)
    {
        var weekAgo = DateTime.UtcNow.AddDays(-7);
        var weekActivities = activities.Where(a => a.CreatedAt >= weekAgo).ToList();
        
        if (!weekActivities.Any())
            return 0.0;

        var dailyTotals = weekActivities
            .GroupBy(a => a.CreatedAt.Date)
            .Select(g => g.Sum(a => a.CarbonFootprint))
            .ToList();

        return Math.Round(dailyTotals.Average(), 2);
    }

    public double CalculateMonthlyTotal(List<Activity> activities)
    {
        var monthAgo = DateTime.UtcNow.AddDays(-30);
        return Math.Round(
            activities.Where(a => a.CreatedAt >= monthAgo).Sum(a => a.CarbonFootprint),
            2
        );
    }

    public Dictionary<ActivityCategory, double> GetCategoryBreakdown(List<Activity> activities)
    {
        return activities
            .GroupBy(a => a.Category)
            .ToDictionary(
                g => g.Key,
                g => Math.Round(g.Sum(a => a.CarbonFootprint), 2)
            );
    }

    public string GetEquivalence(double kgCO2)
    {
        // Arbres à planter (1 arbre absorbe ~21 kg CO2/an)
        var trees = Math.Ceiling(kgCO2 / 21.0);
        return $"{trees} arbre(s) à planter pour compenser";
    }

    public string GetColorCode(double kgCO2, double goal)
    {
        var percentage = (kgCO2 / goal) * 100;
        
        if (percentage <= 80)
            return "#4CAF50"; // Vert
        else if (percentage <= 100)
            return "#FF9800"; // Orange
        else
            return "#F44336"; // Rouge
    }
}

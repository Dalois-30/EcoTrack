using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcoTrack.Models;
using EcoTrack.Services;
using System.Collections.ObjectModel;

namespace EcoTrack.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private readonly ActivityService _activityService;
    private readonly CarbonCalculationService _carbonService;

    [ObservableProperty]
    private string userName = string.Empty;

    [ObservableProperty]
    private int userLevel;

    [ObservableProperty]
    private int experiencePoints;

    [ObservableProperty]
    private int xpForNextLevel;

    [ObservableProperty]
    private double dailyCarbonFootprint;

    [ObservableProperty]
    private double dailyGoal;

    [ObservableProperty]
    private string dailyGoalColor = "#4CAF50";

    [ObservableProperty]
    private double weeklyAverage;

    [ObservableProperty]
    private double monthlyTotal;

    [ObservableProperty]
    private int currentStreak;

    [ObservableProperty]
    private int todayActivitiesCount;

    [ObservableProperty]
    private string equivalenceText = string.Empty;

    [ObservableProperty]
    private ObservableCollection<ActivitySummary> recentActivities = new();

    [ObservableProperty]
    private bool isLoading;

    public DashboardViewModel(
        AuthService authService,
        ActivityService activityService,
        CarbonCalculationService carbonService)
    {
        _authService = authService;
        _activityService = activityService;
        _carbonService = carbonService;
    }

    [RelayCommand]
    async Task LoadDataAsync()
    {
        if (_authService.CurrentUser == null)
            return;

        IsLoading = true;

        try
        {
            var user = _authService.CurrentUser;
            UserName = user.FullName;
            UserLevel = user.Level;
            ExperiencePoints = user.ExperiencePoints;
            CurrentStreak = user.CurrentStreak;
            DailyGoal = user.DailyGoal;

            // Calculate XP for next level
            var gamificationService = new GamificationService(null!); // TODO: Fix injection
            XpForNextLevel = gamificationService.GetXpForNextLevel(UserLevel);

            // Get activities
            var todayActivities = await _activityService.GetTodayActivitiesAsync(user.Id);
            var allActivities = await _activityService.GetUserActivitiesAsync(user.Id, 30);

            TodayActivitiesCount = todayActivities.Count;
            DailyCarbonFootprint = _carbonService.CalculateDailyTotal(todayActivities);
            WeeklyAverage = _carbonService.CalculateWeeklyAverage(allActivities);
            MonthlyTotal = _carbonService.CalculateMonthlyTotal(allActivities);

            DailyGoalColor = _carbonService.GetColorCode(DailyCarbonFootprint, DailyGoal);
            EquivalenceText = _carbonService.GetEquivalence(MonthlyTotal);

            // Load recent activities
            RecentActivities.Clear();
            foreach (var activity in todayActivities.Take(5))
            {
                RecentActivities.Add(new ActivitySummary
                {
                    Title = GetActivityTitle(activity),
                    Value = $"{activity.Value} {activity.Unit}",
                    CarbonFootprint = $"{activity.CarbonFootprint} kg CO2",
                    Icon = GetActivityIcon(activity.Category),
                    Time = activity.CreatedAt.ToString("HH:mm")
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading dashboard: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    async Task NavigateToAddActivityAsync()
    {
        await Shell.Current.GoToAsync("AddActivityPage");
    }

    [RelayCommand]
    async Task NavigateToStatisticsAsync()
    {
        await Shell.Current.GoToAsync("StatisticsPage");
    }

    private string GetActivityTitle(Activity activity)
    {
        return activity.Type.ToString() switch
        {
            "VoitureEssence" => "Voiture essence",
            "VoitureDiesel" => "Voiture diesel",
            "VoitureElectrique" => "Voiture électrique",
            "Bus" => "Transport en commun",
            "Velo" => "Vélo",
            "Marche" => "Marche",
            "ViandeRouge" => "Viande rouge",
            "Volaille" => "Volaille",
            "Vegetarien" => "Repas végétarien",
            "Vegan" => "Repas vegan",
            _ => activity.Type.ToString()
        };
    }

    private string GetActivityIcon(ActivityCategory category)
    {
        return category switch
        {
            ActivityCategory.Transport => "🚗",
            ActivityCategory.Alimentation => "🍽️",
            ActivityCategory.Energie => "⚡",
            ActivityCategory.Dechets => "♻️",
            _ => "📊"
        };
    }
}

public class ActivitySummary
{
    public string Title { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string CarbonFootprint { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
}

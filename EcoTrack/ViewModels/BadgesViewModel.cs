using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcoTrack.Models;
using EcoTrack.Services;
using System.Collections.ObjectModel;

namespace EcoTrack.ViewModels;

public partial class BadgesViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private readonly Data.EcoTrackContext _context;

    [ObservableProperty]
    private ObservableCollection<BadgeItem> unlockedBadges = new();

    [ObservableProperty]
    private ObservableCollection<BadgeItem> lockedBadges = new();

    [ObservableProperty]
    private int totalBadges;

    [ObservableProperty]
    private int unlockedCount;

    [ObservableProperty]
    private bool isLoading;

    public BadgesViewModel(AuthService authService, Data.EcoTrackContext context)
    {
        _authService = authService;
        _context = context;
    }

    [RelayCommand]
    async Task LoadBadgesAsync()
    {
        if (_authService.CurrentUser == null)
            return;

        IsLoading = true;

        try
        {
            var allBadges = _context.Badges.ToList();
            var userBadgeIds = _context.UserBadges
                .Where(ub => ub.UserId == _authService.CurrentUser.Id)
                .Select(ub => ub.BadgeId)
                .ToHashSet();

            UnlockedBadges.Clear();
            LockedBadges.Clear();

            foreach (var badge in allBadges)
            {
                var badgeItem = new BadgeItem
                {
                    Id = badge.Id,
                    Name = badge.Name,
                    Description = badge.Description,
                    Icon = GetBadgeIcon(badge.IconName),
                    XpReward = badge.XpReward,
                    IsUnlocked = userBadgeIds.Contains(badge.Id)
                };

                if (badgeItem.IsUnlocked)
                {
                    var userBadge = _context.UserBadges
                        .FirstOrDefault(ub => ub.UserId == _authService.CurrentUser.Id && ub.BadgeId == badge.Id);
                    badgeItem.UnlockedDate = userBadge?.UnlockedAt.ToString("dd/MM/yyyy");
                    UnlockedBadges.Add(badgeItem);
                }
                else
                {
                    LockedBadges.Add(badgeItem);
                }
            }

            TotalBadges = allBadges.Count;
            UnlockedCount = UnlockedBadges.Count;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private string GetBadgeIcon(string iconName)
    {
        return iconName switch
        {
            "first_step" => "🎯",
            "week" => "📅",
            "warrior" => "⚔️",
            "hundred" => "💯",
            "reduce_20" => "📉",
            "reduce_50" => "📊",
            "transport_champ" => "🚌",
            "vegan" => "🌱",
            "challenge_master" => "🏆",
            "hero" => "🦸",
            _ => "🏅"
        };
    }
}

public class BadgeItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int XpReward { get; set; }
    public bool IsUnlocked { get; set; }
    public string? UnlockedDate { get; set; }
}

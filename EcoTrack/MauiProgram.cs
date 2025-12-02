using EcoTrack.Data;
using EcoTrack.Services;
using EcoTrack.ViewModels;
using EcoTrack.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;

namespace EcoTrack;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("Roboto-Regular.ttf", "RobotoRegular");
                fonts.AddFont("Roboto-Bold.ttf", "RobotoBold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Database
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "ecotrack.db3");
        builder.Services.AddDbContext<EcoTrackContext>(options =>
            options.UseSqlite($"Filename={dbPath}"));

        // Services
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<CarbonCalculationService>();
        builder.Services.AddTransient<ActivityService>();
        builder.Services.AddTransient<GamificationService>();
        builder.Services.AddTransient<RecommendationService>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<AddActivityViewModel>();
        builder.Services.AddTransient<BadgesViewModel>();

        // Views
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<AddActivityPage>();
        builder.Services.AddTransient<BadgesPage>();

        return builder.Build();
    }
}

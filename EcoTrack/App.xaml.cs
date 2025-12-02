using EcoTrack.Services;

namespace EcoTrack;

public partial class App : Application
{
    private readonly AuthService _authService;
    private readonly DatabaseService _databaseService;

    public App(AuthService authService, DatabaseService databaseService)
    {
        InitializeComponent();

        _authService = authService;
        _databaseService = databaseService;

        MainPage = new AppShell();
    }

    protected override async void OnStart()
    {
        base.OnStart();

        // Initialize database
        await _databaseService.InitializeDatabaseAsync();

        // Try to restore user session
        var sessionRestored = await _authService.RestoreSessionAsync();
        
        if (sessionRestored)
        {
            await Shell.Current.GoToAsync("//MainPage");
        }
        else
        {
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}

using EcoTrack.Views;

namespace EcoTrack;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for navigation
        Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
        Routing.RegisterRoute(nameof(AddActivityPage), typeof(AddActivityPage));
        Routing.RegisterRoute("ForgotPasswordPage", typeof(LoginPage)); // Placeholder
    }
}

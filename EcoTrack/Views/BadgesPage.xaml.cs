using EcoTrack.ViewModels;

namespace EcoTrack.Views;

public partial class BadgesPage : ContentPage
{
    private readonly BadgesViewModel _viewModel;

    public BadgesPage(BadgesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadBadgesCommand.ExecuteAsync(null);
    }
}

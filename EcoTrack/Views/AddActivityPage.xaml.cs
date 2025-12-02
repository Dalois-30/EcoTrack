using EcoTrack.ViewModels;

namespace EcoTrack.Views;

public partial class AddActivityPage : ContentPage
{
    private readonly AddActivityViewModel _viewModel;

    public AddActivityPage(AddActivityViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    private void OnTypeSelected(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        if (picker.SelectedItem != null)
        {
            _viewModel.SetType(picker.SelectedItem.ToString()!);
        }
    }
}

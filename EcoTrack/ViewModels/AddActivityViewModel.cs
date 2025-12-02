using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcoTrack.Models;
using EcoTrack.Services;
using System.Collections.ObjectModel;

namespace EcoTrack.ViewModels;

public partial class AddActivityViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private readonly ActivityService _activityService;

    [ObservableProperty]
    private ActivityCategory selectedCategory;

    [ObservableProperty]
    private ActivityType selectedType;

    [ObservableProperty]
    private double value;

    [ObservableProperty]
    private string notes = string.Empty;

    [ObservableProperty]
    private ObservableCollection<string> availableTypes = new();

    [ObservableProperty]
    private string unitLabel = "km";

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string successMessage = string.Empty;

    public ObservableCollection<string> Categories { get; } = new()
    {
        "Transport",
        "Alimentation",
        "Energie",
        "Dechets"
    };

    public AddActivityViewModel(AuthService authService, ActivityService activityService)
    {
        _authService = authService;
        _activityService = activityService;
        
        UpdateAvailableTypes();
    }

    partial void OnSelectedCategoryChanged(ActivityCategory value)
    {
        UpdateAvailableTypes();
    }

    private void UpdateAvailableTypes()
    {
        AvailableTypes.Clear();

        var types = SelectedCategory switch
        {
            ActivityCategory.Transport => new[]
            {
                "Voiture essence",
                "Voiture diesel",
                "Voiture électrique",
                "Voiture hybride",
                "Moto",
                "Bus",
                "Vélo",
                "Marche"
            },
            ActivityCategory.Alimentation => new[]
            {
                "Viande rouge",
                "Volaille",
                "Poisson",
                "Végétarien",
                "Vegan"
            },
            ActivityCategory.Energie => new[]
            {
                "Électricité réseau",
                "Électricité solaire",
                "Groupe électrogène",
                "Climatisation"
            },
            ActivityCategory.Dechets => new[]
            {
                "Plastique",
                "Organique",
                "Papier",
                "Verre",
                "Métal",
                "Électronique"
            },
            _ => Array.Empty<string>()
        };

        foreach (var type in types)
        {
            AvailableTypes.Add(type);
        }

        UnitLabel = SelectedCategory switch
        {
            ActivityCategory.Transport => "km",
            ActivityCategory.Alimentation => "repas",
            ActivityCategory.Energie => "kWh",
            ActivityCategory.Dechets => "kg",
            _ => ""
        };
    }

    [RelayCommand]
    async Task SaveActivityAsync()
    {
        if (_authService.CurrentUser == null)
            return;

        if (Value <= 0)
        {
            await Application.Current!.MainPage!.DisplayAlert(
                "Erreur",
                "Veuillez entrer une valeur valide",
                "OK");
            return;
        }

        IsLoading = true;

        try
        {
            await _activityService.AddActivityAsync(
                _authService.CurrentUser.Id,
                SelectedCategory,
                SelectedType,
                Value,
                Notes
            );

            SuccessMessage = "Activité enregistrée avec succès !";
            
            // Reset form
            Value = 0;
            Notes = string.Empty;

            await Task.Delay(1500);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert(
                "Erreur",
                $"Erreur lors de l'enregistrement: {ex.Message}",
                "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    public void SetCategory(string category)
    {
        SelectedCategory = category switch
        {
            "Transport" => ActivityCategory.Transport,
            "Alimentation" => ActivityCategory.Alimentation,
            "Energie" => ActivityCategory.Energie,
            "Dechets" => ActivityCategory.Dechets,
            _ => ActivityCategory.Transport
        };
    }

    public void SetType(string type)
    {
        SelectedType = type switch
        {
            // Transport
            "Voiture essence" => ActivityType.VoitureEssence,
            "Voiture diesel" => ActivityType.VoitureDiesel,
            "Voiture électrique" => ActivityType.VoitureElectrique,
            "Voiture hybride" => ActivityType.VoitureHybride,
            "Moto" => ActivityType.Moto,
            "Bus" => ActivityType.Bus,
            "Vélo" => ActivityType.Velo,
            "Marche" => ActivityType.Marche,
            
            // Alimentation
            "Viande rouge" => ActivityType.ViandeRouge,
            "Volaille" => ActivityType.Volaille,
            "Poisson" => ActivityType.Poisson,
            "Végétarien" => ActivityType.Vegetarien,
            "Vegan" => ActivityType.Vegan,
            
            // Energie
            "Électricité réseau" => ActivityType.ElectriciteReseau,
            "Électricité solaire" => ActivityType.ElectriciteSolaire,
            "Groupe électrogène" => ActivityType.GroupeElectrogene,
            "Climatisation" => ActivityType.Climatisation,
            
            // Dechets
            "Plastique" => ActivityType.DechetPlastique,
            "Organique" => ActivityType.DechetOrganique,
            "Papier" => ActivityType.DechetPapier,
            "Verre" => ActivityType.DechetVerre,
            "Métal" => ActivityType.DechetMetal,
            "Électronique" => ActivityType.DechetElectronique,
            
            _ => ActivityType.VoitureEssence
        };
    }
}

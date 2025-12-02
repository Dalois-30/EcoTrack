using System.ComponentModel.DataAnnotations;

namespace EcoTrack.Models;

public class Activity
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    public ActivityCategory Category { get; set; }

    [Required]
    public ActivityType Type { get; set; }

    public double Value { get; set; }

    public string? Unit { get; set; }

    public double CarbonFootprint { get; set; } // kg CO2

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ModifiedAt { get; set; }

    public string? Notes { get; set; }

    public bool IsSynced { get; set; } = false;
}

public enum ActivityCategory
{
    Transport,
    Alimentation,
    Energie,
    Dechets
}

public enum ActivityType
{
    // Transport
    VoitureEssence,
    VoitureDiesel,
    VoitureElectrique,
    VoitureHybride,
    Moto,
    Bus,
    Velo,
    Marche,

    // Alimentation
    ViandeRouge,
    Volaille,
    Poisson,
    Vegetarien,
    Vegan,

    // Energie
    ElectriciteReseau,
    ElectriciteSolaire,
    GroupeElectrogene,
    Climatisation,

    // Dechets
    DechetPlastique,
    DechetOrganique,
    DechetPapier,
    DechetVerre,
    DechetMetal,
    DechetElectronique
}

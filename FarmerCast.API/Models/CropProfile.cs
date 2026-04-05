namespace FarmerCast.API.Models;

/// <summary>
/// Represents agronomic threshold parameters for a specific crop.
/// Used by the advisory rule engine to generate context-aware recommendations.
/// </summary>
public class CropProfile
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Crop name in English.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Crop name in Hindi.</summary>
    public string NameHindi { get; set; } = string.Empty;

    /// <summary>Crop name in Marathi.</summary>
    public string NameMarathi { get; set; } = string.Empty;

    /// <summary>Maximum wind speed (km/h) safe for pesticide spraying.</summary>
    public double MaxWindSpeedForSpray { get; set; }

    /// <summary>Maximum rain probability (%) under which spraying is acceptable.</summary>
    public double MaxRainProbabilityForSpray { get; set; }

    /// <summary>Maximum relative humidity (%) safe for spraying without fungal risk.</summary>
    public double MaxHumidityForSpray { get; set; }

    /// <summary>Minimum soil moisture (%) below which the crop needs irrigation.</summary>
    public double MinSoilMoistureForIrrigate { get; set; }

    /// <summary>Maximum soil moisture (%) above which irrigation should be skipped.</summary>
    public double MaxSoilMoistureForIrrigate { get; set; }

    /// <summary>Comma-separated list of safe harvest months (e.g. "Mar,Apr").</summary>
    public string HarvestMonths { get; set; } = string.Empty;
}

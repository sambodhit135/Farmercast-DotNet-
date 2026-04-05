namespace FarmerCast.API.Models;

/// <summary>
/// Data transfer object representing weather conditions at a specific point in time.
/// </summary>
public class WeatherDto
{
    /// <summary>Temperature in degrees Celsius.</summary>
    public double Temperature { get; set; }

    /// <summary>Relative humidity percentage (0–100).</summary>
    public double Humidity { get; set; }

    /// <summary>Wind speed in kilometres per hour.</summary>
    public double WindSpeedKmh { get; set; }

    /// <summary>Probability of precipitation as a percentage (0–100).</summary>
    public double RainProbability { get; set; }

    /// <summary>Actual rainfall accumulation in millimetres.</summary>
    public double RainfallMm { get; set; }

    /// <summary>UTC timestamp for this forecast slot.</summary>
    public DateTime ForecastTime { get; set; }

    /// <summary>Human-readable weather description (e.g. "light rain").</summary>
    public string Description { get; set; } = string.Empty;
}

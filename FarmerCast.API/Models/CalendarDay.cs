namespace FarmerCast.API.Models;

/// <summary>
/// Represents a single day in the 7-day crop planning calendar.
/// </summary>
public class CalendarDay
{
    /// <summary>The date this entry represents.</summary>
    public DateTime Date { get; set; }

    /// <summary>Localised day name (e.g. "Monday").</summary>
    public string DayName { get; set; } = string.Empty;

    /// <summary>Advisory for pesticide/fertiliser spraying on this day.</summary>
    public Advisory SprayAdvisory { get; set; } = new();

    /// <summary>Advisory for field irrigation on this day.</summary>
    public Advisory IrrigateAdvisory { get; set; } = new();

    /// <summary>Advisory for harvesting the crop on this day.</summary>
    public Advisory HarvestAdvisory { get; set; } = new();

    /// <summary>Estimated soil moisture percentage on this day.</summary>
    public double EstimatedSoilMoisture { get; set; }

    /// <summary>Weather conditions forecasted for this day.</summary>
    public WeatherDto Weather { get; set; } = new();
}

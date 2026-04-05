using FarmerCast.API.Models;

namespace FarmerCast.API.Services;

/// <summary>
/// Estimates field soil moisture using a simplified water-balance model
/// derived from rainfall accumulation and evapotranspiration over 72 hours.
/// </summary>
public class SoilMoistureEstimator
{
    private const double BaseMoisture = 30.0;        // % starting point
    private const double RainAddPerMm = 2.0;         // % per mm rainfall
    private const double EvapPerDay = 5.0;           // % lost per rain-free day
    private const double MinMoisture = 0.0;
    private const double MaxMoisture = 90.0;

    /// <summary>
    /// Estimates current soil moisture percentage from the last 72 hours of weather data.
    /// </summary>
    /// <param name="last72hrForecasts">
    ///   A list of <see cref="WeatherDto"/> slots covering roughly the last 72 hours
    ///   (OpenWeatherMap returns 3-hourly slots, so expect up to 24 entries).
    /// </param>
    /// <returns>Estimated soil moisture clamped between 0 and 100 %.</returns>
    public double EstimateSoilMoisture(List<WeatherDto> last72hrForecasts)
    {
        if (last72hrForecasts is null || last72hrForecasts.Count == 0)
            return BaseMoisture;

        double totalRainMm = last72hrForecasts.Sum(w => w.RainfallMm);

        // Count rain-free calendar days in the window
        var rainFreeDays = CountRainFreeDays(last72hrForecasts);

        double moisture = BaseMoisture
                          + (totalRainMm * RainAddPerMm)
                          - (rainFreeDays * EvapPerDay);

        return Math.Clamp(moisture, MinMoisture, MaxMoisture);
    }

    // ── helpers ────────────────────────────────────────────────────────────

    private static int CountRainFreeDays(List<WeatherDto> forecasts)
    {
        // Group slots by calendar day and count days with zero or negligible rain
        var byDay = forecasts
            .GroupBy(w => w.ForecastTime.Date)
            .Select(g => g.Sum(w => w.RainfallMm));

        return byDay.Count(dailyRain => dailyRain < 0.1);
    }
}

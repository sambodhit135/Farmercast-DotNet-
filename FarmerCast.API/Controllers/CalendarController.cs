using FarmerCast.API.Data;
using FarmerCast.API.Models;
using FarmerCast.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerCast.API.Controllers;

/// <summary>
/// Produces a 7-day crop planning calendar with per-day advisories
/// for Spray, Irrigate, and Harvest actions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CalendarController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly WeatherService _weatherService;
    private readonly AdvisoryEngine _engine;
    private readonly SoilMoistureEstimator _soilEstimator;

    /// <summary>Initialises the calendar controller.</summary>
    public CalendarController(
        AppDbContext db,
        WeatherService weatherService,
        AdvisoryEngine engine,
        SoilMoistureEstimator soilEstimator)
    {
        _db = db;
        _weatherService = weatherService;
        _engine = engine;
        _soilEstimator = soilEstimator;
    }

    /// <summary>
    /// Returns a 7-day planning calendar for the specified crop at the given location.
    /// </summary>
    /// <param name="cropId">Crop profile ID (1–4).</param>
    /// <param name="lat">Field latitude.</param>
    /// <param name="lon">Field longitude.</param>
    [HttpGet("{cropId}/{lat}/{lon}")]
    public async Task<IActionResult> GetCalendar(int cropId, double lat, double lon)
    {
        var crop = await _db.CropProfiles.FindAsync(cropId);
        if (crop is null)
            return NotFound($"Crop with id {cropId} not found.");

        var allForecasts = await _weatherService.GetForecast7DayAsync(lat, lon);

        // Group 3-hourly slots by calendar day, take up to 7 days
        var byDay = allForecasts
            .GroupBy(f => f.ForecastTime.Date)
            .Take(7)
            .ToList();

        var calendar = new List<CalendarDay>();

        foreach (var dayGroup in byDay)
        {
            var slots = dayGroup.ToList();

            // Representative weather = average of all slots for the day
            var dayWeather = AverageWeather(slots);

            // Soil moisture from the preceding 72 h (use day's own slots as proxy)
            double soilMoisture = _soilEstimator.EstimateSoilMoisture(slots);

            calendar.Add(new CalendarDay
            {
                Date = dayGroup.Key,
                DayName = dayGroup.Key.ToString("dddd"),
                Weather = dayWeather,
                EstimatedSoilMoisture = soilMoisture,
                SprayAdvisory = _engine.GetAdvisory("Spray", crop, dayWeather, soilMoisture),
                IrrigateAdvisory = _engine.GetAdvisory("Irrigate", crop, dayWeather, soilMoisture),
                HarvestAdvisory = _engine.GetAdvisory("Harvest", crop, dayWeather, soilMoisture)
            });
        }

        return Ok(calendar);
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private static WeatherDto AverageWeather(List<WeatherDto> slots)
    {
        if (slots.Count == 0) return new WeatherDto();

        return new WeatherDto
        {
            Temperature = slots.Average(s => s.Temperature),
            Humidity = slots.Average(s => s.Humidity),
            WindSpeedKmh = slots.Average(s => s.WindSpeedKmh),
            RainProbability = slots.Average(s => s.RainProbability),
            RainfallMm = slots.Sum(s => s.RainfallMm),
            ForecastTime = slots.First().ForecastTime,
            Description = slots.First().Description
        };
    }
}

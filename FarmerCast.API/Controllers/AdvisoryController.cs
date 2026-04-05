using FarmerCast.API.Data;
using FarmerCast.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerCast.API.Controllers;

/// <summary>
/// Delivers single-action crop advisories: Spray, Irrigate, or Harvest.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AdvisoryController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly WeatherService _weatherService;
    private readonly AdvisoryEngine _engine;
    private readonly SoilMoistureEstimator _soilEstimator;

    /// <summary>Initialises the advisory controller with all required services.</summary>
    public AdvisoryController(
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
    /// Returns a crop advisory for the specified action, location, and crop.
    /// </summary>
    /// <param name="cropId">ID of the crop profile (1–4).</param>
    /// <param name="lat">Field latitude.</param>
    /// <param name="lon">Field longitude.</param>
    /// <param name="action">Farm action: spray | irrigate | harvest.</param>
    [HttpGet]
    public async Task<IActionResult> GetAdvisory(
        [FromQuery] int cropId,
        [FromQuery] double lat,
        [FromQuery] double lon,
        [FromQuery] string action)
    {
        if (string.IsNullOrWhiteSpace(action))
            return BadRequest("action query parameter is required (spray|irrigate|harvest).");

        var crop = await _db.CropProfiles.FindAsync(cropId);
        if (crop is null)
            return NotFound($"Crop with id {cropId} not found.");

        var weather = await _weatherService.GetCurrentWeatherAsync(lat, lon);
        var forecast72h = await _weatherService.GetForecast7DayAsync(lat, lon);
        var recent72h = forecast72h.Take(24).ToList(); // first 24 × 3-h slots ≈ 72 h
        double soilMoisture = _soilEstimator.EstimateSoilMoisture(recent72h);

        var advisory = _engine.GetAdvisory(action, crop, weather, soilMoisture);
        return Ok(advisory);
    }

    /// <summary>Returns all available crop profiles.</summary>
    [HttpGet("/api/crops")]
    public async Task<IActionResult> GetCrops() =>
        Ok(await _db.CropProfiles.ToListAsync());
}

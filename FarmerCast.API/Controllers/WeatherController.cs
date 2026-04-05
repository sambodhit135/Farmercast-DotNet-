using FarmerCast.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmerCast.API.Controllers;

/// <summary>
/// Provides current conditions and 7-day forecasts from OpenWeatherMap.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly WeatherService _weatherService;

    /// <summary>Initialises controller with the weather service.</summary>
    public WeatherController(WeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    /// <summary>
    /// Returns current weather at the given coordinates.
    /// </summary>
    /// <param name="lat">Latitude in decimal degrees.</param>
    /// <param name="lon">Longitude in decimal degrees.</param>
    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent([FromQuery] double lat, [FromQuery] double lon)
    {
        if (lat == 0 && lon == 0)
            return BadRequest("Valid lat and lon query parameters are required.");

        var weather = await _weatherService.GetCurrentWeatherAsync(lat, lon);
        return Ok(weather);
    }

    /// <summary>
    /// Returns the 7-day (56-slot) weather forecast at the given coordinates.
    /// </summary>
    /// <param name="lat">Latitude in decimal degrees.</param>
    /// <param name="lon">Longitude in decimal degrees.</param>
    [HttpGet("forecast")]
    public async Task<IActionResult> GetForecast([FromQuery] double lat, [FromQuery] double lon)
    {
        if (lat == 0 && lon == 0)
            return BadRequest("Valid lat and lon query parameters are required.");

        var forecast = await _weatherService.GetForecast7DayAsync(lat, lon);
        return Ok(forecast);
    }
}

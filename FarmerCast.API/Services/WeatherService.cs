using System.Text.Json;
using FarmerCast.API.Models;
using Microsoft.Extensions.Caching.Memory;

namespace FarmerCast.API.Services;

/// <summary>
/// Fetches current and forecast weather data from OpenWeatherMap,
/// with 15-minute in-memory caching to reduce API quota usage.
/// </summary>
public class WeatherService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    private readonly ILogger<WeatherService> _logger;

    private static readonly TimeSpan CacheSlidingExpiry = TimeSpan.FromMinutes(15);

    /// <summary>Initialises weather service dependencies.</summary>
    public WeatherService(
        IHttpClientFactory httpClientFactory,
        IMemoryCache cache,
        IConfiguration configuration,
        ILogger<WeatherService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _configuration = configuration;
        _logger = logger;
    }

    // ── Public API ──────────────────────────────────────────────────────────

    /// <summary>
    /// Returns current weather conditions at the specified coordinates.
    /// Results are cached for 15 minutes per (lat, lon) pair.
    /// </summary>
    public async Task<WeatherDto> GetCurrentWeatherAsync(double lat, double lon)
    {
        string cacheKey = $"weather_{lat}_{lon}";

        if (_cache.TryGetValue(cacheKey, out WeatherDto? cached) && cached is not null)
            return cached;

        var result = await FetchCurrentAsync(lat, lon);

        _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
        {
            SlidingExpiration = CacheSlidingExpiry
        });

        return result;
    }

    /// <summary>
    /// Returns a 7-day (56 × 3-hourly slots) forecast for the specified coordinates.
    /// Results are cached for 15 minutes per (lat, lon) pair.
    /// </summary>
    public async Task<List<WeatherDto>> GetForecast7DayAsync(double lat, double lon)
    {
        string cacheKey = $"forecast_{lat}_{lon}";

        if (_cache.TryGetValue(cacheKey, out List<WeatherDto>? cached) && cached is not null)
            return cached;

        var result = await FetchForecastAsync(lat, lon);

        _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
        {
            SlidingExpiration = CacheSlidingExpiry
        });

        return result;
    }

    // ── Private helpers ─────────────────────────────────────────────────────

    private string ApiKey =>
        _configuration["OpenWeatherMap:ApiKey"]
        ?? throw new InvalidOperationException("OpenWeatherMap API key is not configured.");

    private string BaseUrl =>
        _configuration["OpenWeatherMap:BaseUrl"]
        ?? "https://api.openweathermap.org";

    private async Task<WeatherDto> FetchCurrentAsync(double lat, double lon)
    {
        var client = _httpClientFactory.CreateClient("owm");
        string url = $"{BaseUrl}/data/2.5/weather?lat={lat}&lon={lon}&appid={ApiKey}&units=metric";

        _logger.LogInformation("Fetching current weather for ({Lat}, {Lon})", lat, lon);

        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        var root = doc.RootElement;

        return new WeatherDto
        {
            Temperature = root.GetProperty("main").GetProperty("temp").GetDouble(),
            Humidity = root.GetProperty("main").GetProperty("humidity").GetDouble(),
            WindSpeedKmh = root.GetProperty("wind").GetProperty("speed").GetDouble() * 3.6,
            RainProbability = 0,   // current endpoint doesn't provide PoP
            RainfallMm = root.TryGetProperty("rain", out var rain)
                          && rain.TryGetProperty("1h", out var r1h)
                          ? r1h.GetDouble() : 0,
            ForecastTime = DateTime.UtcNow,
            Description = root.GetProperty("weather")[0].GetProperty("description").GetString() ?? string.Empty
        };
    }

    private async Task<List<WeatherDto>> FetchForecastAsync(double lat, double lon)
    {
        var client = _httpClientFactory.CreateClient("owm");
        string url = $"{BaseUrl}/data/2.5/forecast?lat={lat}&lon={lon}&appid={ApiKey}&units=metric&cnt=56";

        _logger.LogInformation("Fetching 7-day forecast for ({Lat}, {Lon})", lat, lon);

        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);

        var list = doc.RootElement.GetProperty("list");
        var forecasts = new List<WeatherDto>();

        foreach (var item in list.EnumerateArray())
        {
            forecasts.Add(new WeatherDto
            {
                Temperature = item.GetProperty("main").GetProperty("temp").GetDouble(),
                Humidity = item.GetProperty("main").GetProperty("humidity").GetDouble(),
                WindSpeedKmh = item.GetProperty("wind").GetProperty("speed").GetDouble() * 3.6,
                RainProbability = item.TryGetProperty("pop", out var pop) ? pop.GetDouble() * 100 : 0,
                RainfallMm = item.TryGetProperty("rain", out var rain)
                              && rain.TryGetProperty("3h", out var r3h)
                              ? r3h.GetDouble() : 0,
                ForecastTime = DateTimeOffset.FromUnixTimeSeconds(item.GetProperty("dt").GetInt64()).UtcDateTime,
                Description = item.GetProperty("weather")[0].GetProperty("description").GetString() ?? string.Empty
            });
        }

        return forecasts;
    }
}

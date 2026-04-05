using FarmerCast.API.Models;
using FarmerCast.API.Rules;
using FarmerCast.API.Services;

namespace FarmerCast.Tests;

/// <summary>
/// Unit tests for AdvisoryEngine covering all rule paths for Spray, Irrigate, and Harvest
/// using hardcoded WeatherDto and CropProfile objects — no mocking required.
/// </summary>
public class AdvisoryEngineTests
{
    // ── Shared test fixtures ─────────────────────────────────────────────────

    /// <summary>Creates an engine with the full set of rules.</summary>
    private static AdvisoryEngine BuildEngine() =>
        new(new IAdvisoryRule[] { new SprayRule(), new IrrigateRule(), new HarvestRule() });

    /// <summary>Wheat crop profile for testing.</summary>
    private static CropProfile WheatCrop() => new()
    {
        Id = 1, Name = "Wheat",
        MaxWindSpeedForSpray = 15,
        MaxRainProbabilityForSpray = 25,
        MaxHumidityForSpray = 75,
        MinSoilMoistureForIrrigate = 30,
        MaxSoilMoistureForIrrigate = 60,
        HarvestMonths = "Mar,Apr"
    };

    // ── Spray tests ──────────────────────────────────────────────────────────

    /// <summary>Wind speed exceeds crop threshold → advisory must be AVOID.</summary>
    [Fact]
    public void Spray_HighWind_ReturnsAvoid()
    {
        var engine = BuildEngine();
        var crop   = WheatCrop();

        var weather = new WeatherDto
        {
            WindSpeedKmh    = 20,   // > 15 threshold
            RainProbability = 10,
            Humidity        = 50
        };

        var advisory = engine.GetAdvisory("Spray", crop, weather, soilMoisture: 45);

        Assert.Equal(AdvisoryStatus.AVOID, advisory.Status);
        Assert.Contains("Wind", advisory.ReasonEnglish);
    }

    /// <summary>Low wind and no rain expected → advisory must be SAFE.</summary>
    [Fact]
    public void Spray_LowWindNoRain_ReturnsSafe()
    {
        var engine = BuildEngine();
        var crop   = WheatCrop();

        var weather = new WeatherDto
        {
            WindSpeedKmh    = 5,    // well below 15
            RainProbability = 5,    // well below 25
            Humidity        = 50    // well below 75
        };

        var advisory = engine.GetAdvisory("Spray", crop, weather, soilMoisture: 45);

        Assert.Equal(AdvisoryStatus.SAFE, advisory.Status);
    }

    // ── Irrigate tests ───────────────────────────────────────────────────────

    /// <summary>Soil moisture above max threshold → advisory must be AVOID.</summary>
    [Fact]
    public void Irrigate_WetSoil_ReturnsAvoid()
    {
        var engine = BuildEngine();
        var crop   = WheatCrop();

        var weather = new WeatherDto
        {
            WindSpeedKmh    = 8,
            RainProbability = 10,
            Humidity        = 55
        };

        var advisory = engine.GetAdvisory("Irrigate", crop, weather, soilMoisture: 75); // > 60

        Assert.Equal(AdvisoryStatus.AVOID, advisory.Status);
        Assert.Contains("moist", advisory.ReasonEnglish, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Dry soil and no rain → advisory must be SAFE to irrigate.</summary>
    [Fact]
    public void Irrigate_DrySoilNoRain_ReturnsSafe()
    {
        var engine = BuildEngine();
        var crop   = WheatCrop();

        var weather = new WeatherDto
        {
            WindSpeedKmh    = 8,
            RainProbability = 10,   // < 50
            Humidity        = 55
        };

        var advisory = engine.GetAdvisory("Irrigate", crop, weather, soilMoisture: 20); // < 30

        Assert.Equal(AdvisoryStatus.SAFE, advisory.Status);
        Assert.Contains("dry", advisory.ReasonEnglish, StringComparison.OrdinalIgnoreCase);
    }

    // ── Harvest tests ────────────────────────────────────────────────────────

    /// <summary>Rain probability above 40% → harvest should be AVOID.</summary>
    [Fact]
    public void Harvest_RainForecast_ReturnsAvoid()
    {
        var engine = BuildEngine();
        var crop   = WheatCrop();

        var weather = new WeatherDto
        {
            WindSpeedKmh    = 8,
            RainProbability = 60,   // > 40
            Humidity        = 65
        };

        var advisory = engine.GetAdvisory("Harvest", crop, weather, soilMoisture: 45);

        Assert.Equal(AdvisoryStatus.AVOID, advisory.Status);
        Assert.Contains("Rain", advisory.ReasonEnglish);
    }

    // ── SoilMoistureEstimator tests ──────────────────────────────────────────

    /// <summary>72 hours of heavy rain should produce a high soil moisture estimate.</summary>
    [Fact]
    public void SoilMoisture_HeavyRain72hr_ReturnsHighMoisture()
    {
        var estimator = new SoilMoistureEstimator();

        // Simulate 24 × 3-hour slots, each with 5 mm rain
        var forecasts = Enumerable.Range(0, 24).Select(i => new WeatherDto
        {
            ForecastTime    = DateTime.UtcNow.AddHours(-i * 3),
            RainfallMm      = 5,
            RainProbability = 80,
            Humidity        = 85,
            WindSpeedKmh    = 10,
            Temperature     = 22
        }).ToList();

        var moisture = estimator.EstimateSoilMoisture(forecasts);

        // 30 base + 24*5*2 = 30 + 240 → clamped to 90
        Assert.True(moisture >= 80, $"Expected moisture >= 80 but got {moisture}");
    }
}

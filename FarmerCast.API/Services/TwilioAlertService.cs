using FarmerCast.API.Data;
using FarmerCast.API.Models;
using Microsoft.EntityFrameworkCore;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace FarmerCast.API.Services;

/// <summary>
/// Background service that sends daily SMS advisories to registered farmers at 6 AM IST.
/// Uses the Twilio REST API to deliver spray-risk alerts in the farmer's preferred language.
/// </summary>
public class TwilioAlertService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TwilioAlertService> _logger;

    /// <summary>IST is UTC+5:30.</summary>
    private static readonly TimeZoneInfo Ist = TimeZoneInfo.FindSystemTimeZoneById(
        OperatingSystem.IsWindows() ? "India Standard Time" : "Asia/Kolkata");

    /// <summary>Initialises dependencies via constructor injection.</summary>
    public TwilioAlertService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<TwilioAlertService> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Fire immediately on startup for the next 6 AM IST, then every 24 h
        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Ist);
        var next6Am = now.Date.AddHours(6);
        if (now >= next6Am)
            next6Am = next6Am.AddDays(1);

        var delay = next6Am - now;
        _logger.LogInformation("TwilioAlertService: first run in {Delay}", delay);

        await Task.Delay(delay, stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromHours(24));

        do
        {
            try
            {
                await RunAlertsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running daily SMS alerts");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    // ── Core logic ──────────────────────────────────────────────────────────

    private async Task RunAlertsAsync(CancellationToken ct)
    {
        _logger.LogInformation("Running daily SMS advisory alerts at {Time}", DateTime.UtcNow);

        InitTwilio();

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var weatherService = scope.ServiceProvider.GetRequiredService<WeatherService>();
        var engine = scope.ServiceProvider.GetRequiredService<AdvisoryEngine>();

        var farmers = await db.Farmers.ToListAsync(ct);
        var crops = await db.CropProfiles.ToListAsync(ct);

        foreach (var farmer in farmers)
        {
            try
            {
                var crop = crops.FirstOrDefault(c => c.Id == farmer.CropId);
                if (crop is null) continue;

                var weather = await weatherService.GetCurrentWeatherAsync(farmer.Latitude, farmer.Longitude);
                // Use a minimal soil moisture value for the alert (no historical data in background)
                var advisory = engine.GetAdvisory("Spray", crop, weather, soilMoisture: 50);

                if (advisory.Status == AdvisoryStatus.AVOID)
                {
                    string message = farmer.PreferredLanguage switch
                    {
                        "hi" => advisory.ReasonHindi,
                        "mr" => advisory.ReasonMarathi,
                        _ => advisory.ReasonEnglish
                    };

                    await SendSmsAsync(farmer.Phone, $"[FarmerCast] {message}");
                    _logger.LogInformation("SMS sent to {Phone} for farmer {Name}", farmer.Phone, farmer.Name);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process farmer {Id}", farmer.Id);
            }
        }
    }

    private void InitTwilio()
    {
        var accountSid = _configuration["Twilio:AccountSid"];
        var authToken = _configuration["Twilio:AuthToken"];
        if (!string.IsNullOrWhiteSpace(accountSid) && !string.IsNullOrWhiteSpace(authToken))
            TwilioClient.Init(accountSid, authToken);
    }

    private async Task SendSmsAsync(string toNumber, string body)
    {
        var fromNumber = _configuration["Twilio:FromNumber"]
                         ?? throw new InvalidOperationException("Twilio FromNumber not configured.");

        await MessageResource.CreateAsync(
            body: body,
            from: new Twilio.Types.PhoneNumber(fromNumber),
            to: new Twilio.Types.PhoneNumber(toNumber)
        );
    }
}

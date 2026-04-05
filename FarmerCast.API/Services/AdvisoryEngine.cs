using FarmerCast.API.Models;
using FarmerCast.API.Rules;

namespace FarmerCast.API.Services;

/// <summary>
/// Core advisory engine that evaluates registered rules in priority order
/// and returns the first matching <see cref="Advisory"/> for a given action.
/// </summary>
public class AdvisoryEngine
{
    private readonly IEnumerable<IAdvisoryRule> _rules;

    /// <summary>
    /// Initialises the engine with all registered advisory rules.
    /// </summary>
    public AdvisoryEngine(IEnumerable<IAdvisoryRule> rules)
    {
        _rules = rules;
    }

    /// <summary>
    /// Evaluates rules for the requested <paramref name="action"/> and returns
    /// the first advisory that fires, or a default SAFE advisory if none match.
    /// </summary>
    /// <param name="action">Farm action: "Spray", "Irrigate", or "Harvest".</param>
    /// <param name="crop">The crop profile providing threshold values.</param>
    /// <param name="weather">Current or forecasted weather readings.</param>
    /// <param name="soilMoisture">Estimated soil moisture percentage (0–100).</param>
    /// <returns>The highest-priority matching <see cref="Advisory"/>.</returns>
    public Advisory GetAdvisory(string action, CropProfile crop, WeatherDto weather, double soilMoisture)
    {
        foreach (var rule in _rules.Where(r => r.Action.Equals(action, StringComparison.OrdinalIgnoreCase)))
        {
            var advisory = rule.Evaluate(crop, weather, soilMoisture);
            if (advisory is not null)
                return advisory;
        }

        // Fallback — should not normally be reached
        return new Advisory
        {
            Action = action,
            Status = AdvisoryStatus.SAFE,
            ReasonEnglish = "No specific conditions detected. Safe to proceed.",
            ReasonHindi = "कोई विशेष स्थिति नहीं। आगे बढ़ना सुरक्षित है।",
            ReasonMarathi = "कोणती विशेष समस्या नाही. पुढे जाणे सुरक्षित आहे.",
            ConfidencePercent = 60
        };
    }
}

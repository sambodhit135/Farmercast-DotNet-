using FarmerCast.API.Models;

namespace FarmerCast.API.Rules;

/// <summary>
/// Contract for a single advisory rule.
/// Each rule evaluates one set of conditions and may produce an <see cref="Advisory"/>.
/// </summary>
public interface IAdvisoryRule
{
    /// <summary>The farm action this rule applies to (Spray / Irrigate / Harvest).</summary>
    string Action { get; }

    /// <summary>
    /// Evaluate conditions and return an <see cref="Advisory"/> if this rule fires,
    /// or <c>null</c> to allow the next rule to evaluate.
    /// </summary>
    Advisory? Evaluate(CropProfile crop, WeatherDto weather, double soilMoisture);
}

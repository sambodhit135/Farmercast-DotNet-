using FarmerCast.API.Models;

namespace FarmerCast.API.Rules;

/// <summary>
/// Evaluates harvest-safety conditions based on rain probability and humidity.
/// </summary>
public class HarvestRule : IAdvisoryRule
{
    /// <inheritdoc />
    public string Action => "Harvest";

    /// <inheritdoc />
    public Advisory? Evaluate(CropProfile crop, WeatherDto weather, double soilMoisture)
    {
        // ── AVOID: rain forecast ───────────────────────────────────────────
        if (weather.RainProbability > 40)
        {
            return new Advisory
            {
                Action = Action,
                Status = AdvisoryStatus.AVOID,
                ReasonEnglish = "Rain forecast. Delay harvest to avoid crop damage.",
                ReasonHindi = "बारिश का पूर्वानुमान है। कटाई टालें।",
                ReasonMarathi = "पाऊस पडण्याची शक्यता आहे. कापणी पुढे ढकला.",
                ConfidencePercent = 88
            };
        }

        // ── AVOID: high humidity → mold risk ──────────────────────────────
        if (weather.Humidity > 80)
        {
            return new Advisory
            {
                Action = Action,
                Status = AdvisoryStatus.AVOID,
                ReasonEnglish = "High humidity. Risk of mold if harvested now.",
                ReasonHindi = "नमी अधिक है। अभी कटाई से फफूंद लग सकती है।",
                ReasonMarathi = "आर्द्रता जास्त आहे. आत्ता कापणी केल्यास बुरशी येईल.",
                ConfidencePercent = 85
            };
        }

        // ── SAFE ──────────────────────────────────────────────────────────
        return new Advisory
        {
            Action = Action,
            Status = AdvisoryStatus.SAFE,
            ReasonEnglish = "Conditions good for harvest today.",
            ReasonHindi = "आज कटाई के लिए मौसम अनुकूल है।",
            ReasonMarathi = "आज कापणीसाठी परिस्थिती चांगली आहे.",
            ConfidencePercent = 90
        };
    }
}

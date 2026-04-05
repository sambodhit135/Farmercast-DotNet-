using FarmerCast.API.Models;
using FarmerCast.API.Rules;

namespace FarmerCast.API.Rules;

/// <summary>
/// Evaluates spray-safety conditions against crop-specific thresholds.
/// Rules are evaluated in priority order: wind → rain probability → humidity → caution → safe.
/// </summary>
public class SprayRule : IAdvisoryRule
{
    /// <inheritdoc />
    public string Action => "Spray";

    /// <inheritdoc />
    public Advisory? Evaluate(CropProfile crop, WeatherDto weather, double soilMoisture)
    {
        // ── AVOID: wind too strong ─────────────────────────────────────────
        if (weather.WindSpeedKmh > crop.MaxWindSpeedForSpray)
        {
            return new Advisory
            {
                Action = Action,
                Status = AdvisoryStatus.AVOID,
                ReasonEnglish = "Wind too strong for spraying. Wait for calmer conditions.",
                ReasonHindi = "हवा तेज़ है, छिड़काव न करें।",
                ReasonMarathi = "वारा जास्त आहे, फवारणी करू नका।",
                ConfidencePercent = 95
            };
        }

        // ── AVOID: rain expected ───────────────────────────────────────────
        if (weather.RainProbability > crop.MaxRainProbabilityForSpray)
        {
            return new Advisory
            {
                Action = Action,
                Status = AdvisoryStatus.AVOID,
                ReasonEnglish = "Rain expected. Spray will wash off.",
                ReasonHindi = "बारिश की संभावना है। छिड़काव बर्बाद होगा।",
                ReasonMarathi = "पाऊस येण्याची शक्यता आहे. फवारणी वाया जाईल।",
                ConfidencePercent = 90
            };
        }

        // ── AVOID: humidity too high ───────────────────────────────────────
        if (weather.Humidity > crop.MaxHumidityForSpray)
        {
            return new Advisory
            {
                Action = Action,
                Status = AdvisoryStatus.AVOID,
                ReasonEnglish = "Humidity too high. Fungal risk if spraying now.",
                ReasonHindi = "नमी बहुत अधिक है। अभी छिड़काव से फफूंद का खतरा।",
                ReasonMarathi = "आर्द्रता जास्त आहे. बुरशीचा धोका आहे।",
                ConfidencePercent = 85
            };
        }

        // ── CAUTION: any value within 20 % of threshold ───────────────────
        bool windNear = weather.WindSpeedKmh > crop.MaxWindSpeedForSpray * 0.8;
        bool rainNear = weather.RainProbability > crop.MaxRainProbabilityForSpray * 0.8;
        bool humidNear = weather.Humidity > crop.MaxHumidityForSpray * 0.8;

        if (windNear || rainNear || humidNear)
        {
            return new Advisory
            {
                Action = Action,
                Status = AdvisoryStatus.CAUTION,
                ReasonEnglish = "Conditions are borderline. Spray with caution and monitor closely.",
                ReasonHindi = "मौसम की स्थिति सीमा पर है। सावधानी से छिड़काव करें।",
                ReasonMarathi = "परिस्थिती सीमेवर आहे. काळजीपूर्वक फवारणी करा.",
                ConfidencePercent = 70
            };
        }

        // ── SAFE ──────────────────────────────────────────────────────────
        return new Advisory
        {
            Action = Action,
            Status = AdvisoryStatus.SAFE,
            ReasonEnglish = "Good window for spraying. Wind and humidity within safe limits.",
            ReasonHindi = "छिड़काव के लिए उचित समय है। हवा और नमी सुरक्षित सीमा में हैं।",
            ReasonMarathi = "फवारणीसाठी चांगली वेळ आहे. वारा आणि आर्द्रता सुरक्षित आहे.",
            ConfidencePercent = 90
        };
    }
}

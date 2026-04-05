using FarmerCast.API.Models;

namespace FarmerCast.API.Rules;

/// <summary>
/// Evaluates irrigation-necessity conditions.
/// Rules are evaluated in priority order: over-watered → rain coming → dry soil → safe.
/// </summary>
public class IrrigateRule : IAdvisoryRule
{
    /// <inheritdoc />
    public string Action => "Irrigate";

    /// <inheritdoc />
    public Advisory? Evaluate(CropProfile crop, WeatherDto weather, double soilMoisture)
    {
        // ── AVOID: soil already moist ──────────────────────────────────────
        if (soilMoisture > crop.MaxSoilMoistureForIrrigate)
        {
            return new Advisory
            {
                Action = Action,
                Status = AdvisoryStatus.AVOID,
                ReasonEnglish = "Soil is moist enough. Skip irrigation today.",
                ReasonHindi = "मिट्टी में पर्याप्त नमी है। आज सिंचाई न करें।",
                ReasonMarathi = "जमिनीत पुरेसा ओलावा आहे. आज पाणी देऊ नका।",
                ConfidencePercent = 92
            };
        }

        // ── AVOID: rain expected this evening ─────────────────────────────
        if (weather.RainProbability > 50)
        {
            return new Advisory
            {
                Action = Action,
                Status = AdvisoryStatus.AVOID,
                ReasonEnglish = "Rain expected by evening. No need to irrigate.",
                ReasonHindi = "शाम तक बारिश होने की संभावना है।",
                ReasonMarathi = "संध्याकाळपर्यंत पाऊस येईल.",
                ConfidencePercent = 85
            };
        }

        // ── SAFE: soil is dry — act now ────────────────────────────────────
        if (soilMoisture < crop.MinSoilMoistureForIrrigate)
        {
            return new Advisory
            {
                Action = Action,
                Status = AdvisoryStatus.SAFE,
                ReasonEnglish = "Soil is dry. Irrigate today for best results.",
                ReasonHindi = "मिट्टी सूखी है। आज सिंचाई करें।",
                ReasonMarathi = "जमीन कोरडी आहे. आज पाणी द्या.",
                ConfidencePercent = 95
            };
        }

        // ── SAFE: moisture in acceptable range ────────────────────────────
        return new Advisory
        {
            Action = Action,
            Status = AdvisoryStatus.SAFE,
            ReasonEnglish = "Soil moisture is within acceptable range. Irrigation optional.",
            ReasonHindi = "मिट्टी की नमी सामान्य सीमा में है। सिंचाई वैकल्पिक है।",
            ReasonMarathi = "मातीतील ओलावा सामान्य आहे. सिंचन ऐच्छिक आहे.",
            ConfidencePercent = 75
        };
    }
}

namespace FarmerCast.API.Models;

/// <summary>Advisory status indicating the safety level of a farm action.</summary>
public enum AdvisoryStatus
{
    /// <summary>Conditions are favourable — proceed with the action.</summary>
    SAFE,

    /// <summary>Conditions are borderline — proceed with care.</summary>
    CAUTION,

    /// <summary>Conditions are unfavourable — avoid the action today.</summary>
    AVOID
}

/// <summary>
/// A structured recommendation for a specific farm action on a given day.
/// </summary>
public class Advisory
{
    /// <summary>The farm action being advised (Spray / Irrigate / Harvest).</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Safety classification for this action.</summary>
    public AdvisoryStatus Status { get; set; }

    /// <summary>Reason in English.</summary>
    public string ReasonEnglish { get; set; } = string.Empty;

    /// <summary>Reason in Hindi.</summary>
    public string ReasonHindi { get; set; } = string.Empty;

    /// <summary>Reason in Marathi.</summary>
    public string ReasonMarathi { get; set; } = string.Empty;

    /// <summary>Next UTC timestamp when conditions are expected to be safe (nullable).</summary>
    public DateTime? NextSafeWindow { get; set; }

    /// <summary>Engine confidence in this advisory (0–100).</summary>
    public int ConfidencePercent { get; set; }
}

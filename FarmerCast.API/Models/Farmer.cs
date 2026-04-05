namespace FarmerCast.API.Models;

/// <summary>
/// Represents a farmer registered for SMS advisory alerts.
/// </summary>
public class Farmer
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Farmer's full name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Mobile number in E.164 format (e.g. +919876543210).</summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>Foreign key to the crop the farmer grows.</summary>
    public int CropId { get; set; }

    /// <summary>Field latitude for weather lookup.</summary>
    public double Latitude { get; set; }

    /// <summary>Field longitude for weather lookup.</summary>
    public double Longitude { get; set; }

    /// <summary>ISO language code for SMS messages: "en", "hi", or "mr".</summary>
    public string PreferredLanguage { get; set; } = "en";
}

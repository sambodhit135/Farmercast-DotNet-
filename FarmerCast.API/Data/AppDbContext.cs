using FarmerCast.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmerCast.API.Data;

/// <summary>
/// Entity Framework Core database context for FarmerCast.
/// Contains <see cref="CropProfile"/> and <see cref="Farmer"/> entity sets with seed data.
/// </summary>
public class AppDbContext : DbContext
{
    /// <inheritdoc />
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>All registered crop profiles.</summary>
    public DbSet<CropProfile> CropProfiles { get; set; } = null!;

    /// <summary>All farmers subscribed to SMS alerts.</summary>
    public DbSet<Farmer> Farmers { get; set; } = null!;

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ─── Seed 4 crop profiles ───────────────────────────────────────────
        modelBuilder.Entity<CropProfile>().HasData(
            new CropProfile
            {
                Id = 1,
                Name = "Wheat",
                NameHindi = "गेहूं",
                NameMarathi = "गहू",
                MaxWindSpeedForSpray = 15,
                MaxRainProbabilityForSpray = 25,
                MaxHumidityForSpray = 75,
                MinSoilMoistureForIrrigate = 30,
                MaxSoilMoistureForIrrigate = 60,
                HarvestMonths = "Mar,Apr"
            },
            new CropProfile
            {
                Id = 2,
                Name = "Cotton",
                NameHindi = "कपास",
                NameMarathi = "कापूस",
                MaxWindSpeedForSpray = 12,
                MaxRainProbabilityForSpray = 30,
                MaxHumidityForSpray = 70,
                MinSoilMoistureForIrrigate = 35,
                MaxSoilMoistureForIrrigate = 65,
                HarvestMonths = "Oct,Nov"
            },
            new CropProfile
            {
                Id = 3,
                Name = "Soybean",
                NameHindi = "सोयाबीन",
                NameMarathi = "सोयाबीन",
                MaxWindSpeedForSpray = 18,
                MaxRainProbabilityForSpray = 20,
                MaxHumidityForSpray = 80,
                MinSoilMoistureForIrrigate = 40,
                MaxSoilMoistureForIrrigate = 70,
                HarvestMonths = "Sep,Oct"
            },
            new CropProfile
            {
                Id = 4,
                Name = "Sugarcane",
                NameHindi = "गन्ना",
                NameMarathi = "ऊस",
                MaxWindSpeedForSpray = 20,
                MaxRainProbabilityForSpray = 35,
                MaxHumidityForSpray = 85,
                MinSoilMoistureForIrrigate = 50,
                MaxSoilMoistureForIrrigate = 80,
                HarvestMonths = "Nov,Dec,Jan,Feb"
            }
        );
    }
}

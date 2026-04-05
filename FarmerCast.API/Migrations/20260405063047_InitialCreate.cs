using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FarmerCast.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CropProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    NameHindi = table.Column<string>(type: "TEXT", nullable: false),
                    NameMarathi = table.Column<string>(type: "TEXT", nullable: false),
                    MaxWindSpeedForSpray = table.Column<double>(type: "REAL", nullable: false),
                    MaxRainProbabilityForSpray = table.Column<double>(type: "REAL", nullable: false),
                    MaxHumidityForSpray = table.Column<double>(type: "REAL", nullable: false),
                    MinSoilMoistureForIrrigate = table.Column<double>(type: "REAL", nullable: false),
                    MaxSoilMoistureForIrrigate = table.Column<double>(type: "REAL", nullable: false),
                    HarvestMonths = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CropProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Farmers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: false),
                    CropId = table.Column<int>(type: "INTEGER", nullable: false),
                    Latitude = table.Column<double>(type: "REAL", nullable: false),
                    Longitude = table.Column<double>(type: "REAL", nullable: false),
                    PreferredLanguage = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Farmers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CropProfiles",
                columns: new[] { "Id", "HarvestMonths", "MaxHumidityForSpray", "MaxRainProbabilityForSpray", "MaxSoilMoistureForIrrigate", "MaxWindSpeedForSpray", "MinSoilMoistureForIrrigate", "Name", "NameHindi", "NameMarathi" },
                values: new object[,]
                {
                    { 1, "Mar,Apr", 75.0, 25.0, 60.0, 15.0, 30.0, "Wheat", "गेहूं", "गहू" },
                    { 2, "Oct,Nov", 70.0, 30.0, 65.0, 12.0, 35.0, "Cotton", "कपास", "कापूस" },
                    { 3, "Sep,Oct", 80.0, 20.0, 70.0, 18.0, 40.0, "Soybean", "सोयाबीन", "सोयाबीन" },
                    { 4, "Nov,Dec,Jan,Feb", 85.0, 35.0, 80.0, 20.0, 50.0, "Sugarcane", "गन्ना", "ऊस" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CropProfiles");

            migrationBuilder.DropTable(
                name: "Farmers");
        }
    }
}

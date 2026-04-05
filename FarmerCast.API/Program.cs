using FarmerCast.API.Data;
using FarmerCast.API.Rules;
using FarmerCast.API.Services;
using Microsoft.EntityFrameworkCore;

// ── EF Core migrations (run once from FarmerCast.API directory):
// dotnet ef migrations add InitialCreate
// dotnet ef database update

var builder = WebApplication.CreateBuilder(args);

// ── Database ────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Caching & HTTP ──────────────────────────────────────────────────────────
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient("owm");

// ── Application services ────────────────────────────────────────────────────
builder.Services.AddScoped<WeatherService>();
builder.Services.AddScoped<AdvisoryEngine>();
builder.Services.AddScoped<SoilMoistureEstimator>();

// ── Advisory rules (all IAdvisoryRule implementations) ──────────────────────
builder.Services.AddScoped<IAdvisoryRule, SprayRule>();
builder.Services.AddScoped<IAdvisoryRule, IrrigateRule>();
builder.Services.AddScoped<IAdvisoryRule, HarvestRule>();

// ── Background services ──────────────────────────────────────────────────────
builder.Services.AddHostedService<TwilioAlertService>();

// ── CORS (open for development — restrict in production) ─────────────────────
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", p => p
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader()));

// ── MVC ──────────────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ── Static files (serves FarmerCast.Web from wwwroot) ────────────────────────
builder.Services.AddDirectoryBrowser(); // optional — can be removed in prod

var app = builder.Build();

// ── Auto-migrate and seed on startup ─────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// ── Middleware pipeline ────────────────────────────────────────────────────────
app.UseCors("AllowAll");
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();

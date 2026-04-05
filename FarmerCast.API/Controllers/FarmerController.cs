using FarmerCast.API.Data;
using FarmerCast.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerCast.API.Controllers;

/// <summary>
/// Manages farmer SMS alert subscriptions — register, get, and unsubscribe.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class FarmerController : ControllerBase
{
    private readonly AppDbContext _db;

    /// <summary>Initialises controller with the database context.</summary>
    public FarmerController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Registers a new farmer and subscribes them to daily SMS advisories.
    /// </summary>
    /// <param name="farmer">Farmer registration details.</param>
    [HttpPost]
    public async Task<IActionResult> Register([FromBody] Farmer farmer)
    {
        if (string.IsNullOrWhiteSpace(farmer.Phone))
            return BadRequest("Phone number is required.");

        _db.Farmers.Add(farmer);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = farmer.Id }, farmer);
    }

    /// <summary>
    /// Returns the farmer registration with the specified ID.
    /// </summary>
    /// <param name="id">Farmer primary key.</param>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var farmer = await _db.Farmers.FindAsync(id);
        return farmer is null ? NotFound() : Ok(farmer);
    }

    /// <summary>
    /// Deletes (unsubscribes) the farmer with the specified ID.
    /// </summary>
    /// <param name="id">Farmer primary key.</param>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Unsubscribe(int id)
    {
        var farmer = await _db.Farmers.FindAsync(id);
        if (farmer is null) return NotFound();

        _db.Farmers.Remove(farmer);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Returns all registered farmers.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Farmers.ToListAsync());
}

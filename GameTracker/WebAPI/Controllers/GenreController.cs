using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/genre")]
public class GenreController : ControllerBase
{
    private readonly GameTrackerDbContext _db;

    public GenreController(GameTrackerDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Genres.OrderBy(x => x.Name).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Genres.FindAsync(id);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Genre item)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            _db.Genres.Add(item);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }
        catch (DbUpdateException)
        {
            return BadRequest("Duplicate name.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Genre item)
    {
        if (id != item.Id) return BadRequest("Id mismatch.");

        var existing = await _db.Genres.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Name = item.Name;

        try
        {
            await _db.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Duplicate name.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.Genres.FindAsync(id);
        if (existing == null) return NotFound();

        try
        {
            _db.Genres.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Cannot delete genre due to related data.");
        }
    }
}

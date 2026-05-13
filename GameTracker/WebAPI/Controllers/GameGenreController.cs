using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/gamegenre")]
public class GameGenreController : ControllerBase
{
    private readonly GameTrackerDbContext _db;

    public GameGenreController(GameTrackerDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.GameGenres
            .Include(x => x.Game)
            .Include(x => x.Genre)
            .OrderBy(x => x.GameId).ThenBy(x => x.GenreId)
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.GameGenres
            .Include(x => x.Game)
            .Include(x => x.Genre)
            .FirstOrDefaultAsync(x => x.Id == id);

        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] GameGenre item)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var exists = await _db.GameGenres.AnyAsync(x => x.GameId == item.GameId && x.GenreId == item.GenreId);
        if (exists) return BadRequest("This game already has that genre.");

        try
        {
            _db.GameGenres.Add(item);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }
        catch (DbUpdateException)
        {
            return BadRequest("Invalid foreign key or duplicate.");
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GameGenre item)
    {
        if (id != item.Id) return BadRequest("Id mismatch.");
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var existing = await _db.GameGenres.FindAsync(id);
        if (existing == null) return NotFound();

        var dup = await _db.GameGenres.AnyAsync(x => x.Id != id && x.GameId == item.GameId && x.GenreId == item.GenreId);
        if (dup) return BadRequest("This game already has that genre.");

        existing.GameId = item.GameId;
        existing.GenreId = item.GenreId;

        try
        {
            await _db.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Invalid foreign key or duplicate.");
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.GameGenres.FindAsync(id);
        if (existing == null) return NotFound();

        try
        {
            _db.GameGenres.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Cannot delete game-genre due to related data.");
        }
        catch
        {
            return StatusCode(500);
        }
    }
}

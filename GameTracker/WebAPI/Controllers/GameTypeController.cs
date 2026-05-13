using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/gametype")]
public class GameTypeController : ControllerBase
{
    private readonly GameTrackerDbContext _db;

    public GameTypeController(GameTrackerDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.GameTypes.OrderBy(x => x.Name).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.GameTypes.FindAsync(id);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] GameType item)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            _db.GameTypes.Add(item);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }
        catch (DbUpdateException)
        {
            return BadRequest("Duplicate name.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GameType item)
    {
        if (id != item.Id) return BadRequest("Id mismatch.");

        var existing = await _db.GameTypes.FindAsync(id);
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
        var existing = await _db.GameTypes.FindAsync(id);
        if (existing == null) return NotFound();

        var isUsed = await _db.Games.AnyAsync(g => g.GameTypeId == id);
        if (isUsed) return BadRequest("Cannot delete game type because it is used by one or more games.");

        try
        {
            _db.GameTypes.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Cannot delete game type due to related data.");
        }
    }
}

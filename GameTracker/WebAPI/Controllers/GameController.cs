using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/game")]
public class GameController : ControllerBase
{
    private readonly GameTrackerDbContext _db;
    private readonly IMapper _mapper;

    public GameController(GameTrackerDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    private async Task TryLogAsync(string level, string message)
    {
        try
        {
            _db.ChangeTracker.Clear();
            _db.Logs.Add(new Log
            {
                Timestamp = DateTime.UtcNow,
                Level = level,
                Message = message
            });
            await _db.SaveChangesAsync();
        }
        catch { }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.Games
            .AsNoTracking()
            .Include(g => g.GameType)
            .OrderBy(g => g.Name)
            .ToListAsync();

        await TryLogAsync("Info", $"Games retrieved. Count={items.Count}.");

        return Ok(_mapper.Map<List<GameDto>>(items));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Games
            .AsNoTracking()
            .Include(g => g.GameType)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (item == null)
        {
            await TryLogAsync("Warning", $"Game id={id} not found.");
            return NotFound();
        }

        await TryLogAsync("Info", $"Game id={id} retrieved.");

        return Ok(_mapper.Map<GameDto>(item));
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int count = 10, [FromQuery] int? gameTypeId = null)
    {
        if (page <= 0 || count <= 0)
        {
            await TryLogAsync("Warning", $"Invalid game search paging. Page={page} Count={count}.");
            return BadRequest("page and count must be > 0");
        }

        var query = _db.Games
            .AsNoTracking()
            .Include(g => g.GameType)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(g => g.Name.Contains(q) || g.Description.Contains(q) || g.Developer.Contains(q));
        }

        if (gameTypeId.HasValue)
            query = query.Where(g => g.GameTypeId == gameTypeId.Value);

        var items = await query
            .OrderBy(g => g.Name)
            .Skip((page - 1) * count)
            .Take(count)
            .ToListAsync();

        await TryLogAsync("Info", $"Game search executed. Q={q ?? ""} Page={page} Count={count} GameTypeId={(gameTypeId.HasValue ? gameTypeId.Value.ToString() : "")} Results={items.Count}.");

        return Ok(_mapper.Map<List<GameDto>>(items));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] GameCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var typeOk = await _db.GameTypes.AnyAsync(x => x.Id == dto.GameTypeId);
        if (!typeOk) return BadRequest("Invalid GameTypeId.");

        var dup = await _db.Games.AnyAsync(x => x.Name == dto.Name);
        if (dup) return BadRequest("Duplicate name.");

        var entity = _mapper.Map<Game>(dto);

        try
        {
            _db.Games.Add(entity);
            await _db.SaveChangesAsync();

            await TryLogAsync("Info", $"Game id={entity.Id} created.");

            var created = await _db.Games.AsNoTracking().Include(g => g.GameType).FirstAsync(g => g.Id == entity.Id);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, _mapper.Map<GameDto>(created));
        }
        catch (DbUpdateException)
        {
            await TryLogAsync("Error", $"Duplicate or invalid data while creating game (Name={dto.Name}).");
            return BadRequest("Duplicate name or invalid foreign key.");
        }
        catch
        {
            await TryLogAsync("Error", "Unexpected error while creating game.");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GameUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id and body id must match.");
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var existing = await _db.Games.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
        {
            await TryLogAsync("Warning", $"Game id={id} not found for update.");
            return NotFound();
        }

        var typeOk = await _db.GameTypes.AnyAsync(x => x.Id == dto.GameTypeId);
        if (!typeOk) return BadRequest("Invalid GameTypeId.");

        var dup = await _db.Games.AnyAsync(x => x.Id != id && x.Name == dto.Name);
        if (dup) return BadRequest("Duplicate name.");

        _mapper.Map(dto, existing);

        try
        {
            await _db.SaveChangesAsync();
            await TryLogAsync("Info", $"Game id={id} updated.");
            return NoContent();
        }
        catch (DbUpdateException)
        {
            await TryLogAsync("Error", $"Duplicate or invalid data while updating game id={id}.");
            return BadRequest("Duplicate name or invalid foreign key.");
        }
        catch
        {
            await TryLogAsync("Error", $"Unexpected error while updating game id={id}.");
            return StatusCode(500);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.Games.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
        {
            await TryLogAsync("Warning", $"Game id={id} not found for delete.");
            return NotFound();
        }

        try
        {
            var links = await _db.GameGenres.Where(x => x.GameId == id).ToListAsync();
            if (links.Count > 0) _db.GameGenres.RemoveRange(links);

            _db.Games.Remove(existing);
            await _db.SaveChangesAsync();

            await TryLogAsync("Info", $"Game id={id} deleted.");
            return NoContent();
        }
        catch (DbUpdateException)
        {
            await TryLogAsync("Error", $"Cannot delete game id={id} due to related data.");
            return BadRequest("Cannot delete due to related data.");
        }
        catch
        {
            await TryLogAsync("Error", $"Unexpected error while deleting game id={id}.");
            return StatusCode(500);
        }
    }
}

public class GameDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Developer { get; set; } = null!;
    public DateOnly? ReleaseDate { get; set; }
    public int? MetacriticScore { get; set; }
    public string? CoverImageUrl { get; set; }
    public int GameTypeId { get; set; }
    public string GameTypeName { get; set; } = null!;
}

public class GameCreateDto
{
    [Required, StringLength(150)]
    public string Name { get; set; } = null!;

    [Required, StringLength(1000)]
    public string Description { get; set; } = null!;

    [Required, StringLength(150)]
    public string Developer { get; set; } = null!;

    public DateOnly? ReleaseDate { get; set; }

    [Range(0, 100)]
    public int? MetacriticScore { get; set; }

    [StringLength(500)]
    public string? CoverImageUrl { get; set; }

    [Required]
    public int GameTypeId { get; set; }
}

public class GameUpdateDto : GameCreateDto
{
    [Required]
    public int Id { get; set; }
}

public class GameMappingProfile : Profile
{
    public GameMappingProfile()
    {
        CreateMap<Game, GameDto>()
            .ForMember(d => d.GameTypeName, o => o.MapFrom(s => s.GameType.Name));

        CreateMap<GameCreateDto, Game>();
        CreateMap<GameUpdateDto, Game>().ForMember(d => d.Id, o => o.Ignore());
    }
}
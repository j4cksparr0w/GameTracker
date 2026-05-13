using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Controllers;

[Authorize]
[Authorize(Roles = "Admin")]
public class GameGenreController : Controller
{
    private readonly GameTrackerDbContext _db;
    private const int PageSize = 10;

    public GameGenreController(GameTrackerDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? gameId, int? genreId, int page = 1)
    {
        if (page < 1) page = 1;

        var query = _db.GameGenres
            .Include(x => x.Game)
            .Include(x => x.Genre)
            .AsQueryable();

        if (gameId.HasValue) query = query.Where(x => x.GameId == gameId.Value);
        if (genreId.HasValue) query = query.Where(x => x.GenreId == genreId.Value);

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await query
            .OrderBy(x => x.GameId).ThenBy(x => x.GenreId)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .AsNoTracking()
            .ToListAsync();

        await FillDropDowns(gameId, genreId);

        ViewBag.GameId = gameId;
        ViewBag.GenreId = genreId;
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;

        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        await FillDropDowns();
        return View(new GameGenre());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GameGenre item)
    {
        if (!ModelState.IsValid)
        {
            await FillDropDowns(item.GameId, item.GenreId);
            return View(item);
        }

        var exists = await _db.GameGenres.AnyAsync(x => x.GameId == item.GameId && x.GenreId == item.GenreId);
        if (exists)
        {
            ModelState.AddModelError("", "This relation already exists (Game + Genre).");
            await FillDropDowns(item.GameId, item.GenreId);
            return View(item);
        }

        _db.GameGenres.Add(item);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var item = await _db.GameGenres.FindAsync(id);
        if (item == null) return NotFound();

        await FillDropDowns(item.GameId, item.GenreId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GameGenre item)
    {
        if (id != item.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            await FillDropDowns(item.GameId, item.GenreId);
            return View(item);
        }

        var exists = await _db.GameGenres.AnyAsync(x => x.Id != id && x.GameId == item.GameId && x.GenreId == item.GenreId);
        if (exists)
        {
            ModelState.AddModelError("", "This relation already exists (Game + Genre).");
            await FillDropDowns(item.GameId, item.GenreId);
            return View(item);
        }

        _db.Update(item);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var item = await _db.GameGenres
            .Include(x => x.Game)
            .Include(x => x.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.GameGenres.FindAsync(id);
        if (item != null)
        {
            _db.GameGenres.Remove(item);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task FillDropDowns(object? selectedGame = null, object? selectedGenre = null)
    {
        var games = await _db.Games.OrderBy(g => g.Name).AsNoTracking().ToListAsync();
        var genres = await _db.Genres.OrderBy(g => g.Name).AsNoTracking().ToListAsync();

        ViewBag.Games = new SelectList(games, "Id", "Name", selectedGame);
        ViewBag.Genres = new SelectList(genres, "Id", "Name", selectedGenre);
    }
}

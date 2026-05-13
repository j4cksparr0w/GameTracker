using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;


namespace WebApp.Controllers;

[Authorize]
[Authorize(Roles = "Admin")]

public class GameTypeController : Controller
{
    private readonly GameTrackerDbContext _db;
    private const int PageSize = 10;

    public GameTypeController(GameTrackerDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        if (page < 1) page = 1;

        var query = _db.GameTypes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(x => x.Name.Contains(q));
        }

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await query
            .OrderBy(x => x.Name)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .AsNoTracking()
            .ToListAsync();

        ViewBag.Q = q;
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;

        return View(items);
    }

    public IActionResult Create() => View(new GameType());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GameType item)
    {
        if (!ModelState.IsValid) return View(item);

        try
        {
            _db.GameTypes.Add(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Save failed (maybe duplicate name).");
            return View(item);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var item = await _db.GameTypes.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GameType item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid) return View(item);

        try
        {
            _db.Update(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Save failed (maybe duplicate name).");
            return View(item);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var item = await _db.GameTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.GameTypes.FindAsync(id);
        if (item == null) return RedirectToAction(nameof(Index));

        var inUse = await _db.Games.AnyAsync(g => g.GameTypeId == id);
        if (inUse)
        {
            ModelState.AddModelError("", "Cannot delete this game type because it is used by existing games.");
            return View("Delete", item);
        }

        _db.GameTypes.Remove(item);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

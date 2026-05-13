using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Controllers;

[Authorize]
public class UserGamesController : Controller
{
    private readonly GameTrackerDbContext _db;

    public UserGamesController(GameTrackerDbContext db) => _db = db;

    private int? CurrentUserId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idStr, out var id) ? id : null;
    }

    private async Task LoadGames()
    {
        ViewBag.Games = await _db.Games
            .OrderBy(g => g.Name)
            .Select(g => new SelectListItem { Value = g.Id.ToString(), Text = g.Name })
            .ToListAsync();
    }

    private void LoadStatuses()
    {
        ViewBag.Statuses = new List<SelectListItem>
        {
            new SelectListItem { Value = "Playing", Text = "Playing" },
            new SelectListItem { Value = "Completed", Text = "Completed" },
            new SelectListItem { Value = "Wishlist", Text = "Wishlist" },
            new SelectListItem { Value = "Paused", Text = "Paused" },
            new SelectListItem { Value = "Dropped", Text = "Dropped" }
        };
    }

    public async Task<IActionResult> Index()
    {
        var userId = CurrentUserId();
        if (userId == null) return RedirectToAction("Login", "Account");

        var items = await _db.UserGames
            .Include(x => x.Game)
            .Where(x => x.UserId == userId.Value)
            .OrderByDescending(x => x.ReviewedAt)
            .ThenBy(x => x.Game.Name)
            .AsNoTracking()
            .ToListAsync();

        return View(items);
    }

    public async Task<IActionResult> Create(int? gameId = null)
    {
        await LoadGames();
        LoadStatuses();

        var model = new UserGame();
        if (gameId.HasValue) model.GameId = gameId.Value;

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserGame model)
    {
        var userId = CurrentUserId();
        if (userId == null) return RedirectToAction("Login", "Account");

        await LoadGames();
        LoadStatuses();

        if (!ModelState.IsValid) return View(model);

        model.UserId = userId.Value;
        model.Status = string.IsNullOrWhiteSpace(model.Status) ? "Playing" : model.Status.Trim();
        model.ReviewText = string.IsNullOrWhiteSpace(model.ReviewText) ? null : model.ReviewText.Trim();

        if (model.Rating.HasValue || !string.IsNullOrWhiteSpace(model.ReviewText))
        {
            model.ReviewedAt = DateTime.UtcNow;
            model.IsApproved = false;
            model.ApprovedAt = null;
        }
        else
        {
            model.ReviewedAt = null;
            model.IsApproved = false;
            model.ApprovedAt = null;
        }

        try
        {
            _db.UserGames.Add(model);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Saved.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            var existing = await _db.UserGames
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId.Value && x.GameId == model.GameId);

            if (existing != null)
            {
                TempData["Message"] = "You already have this game in your list. You can edit it.";
                return RedirectToAction(nameof(Edit), new { id = existing.Id });
            }

            ModelState.AddModelError("", "Save failed.");
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var userId = CurrentUserId();
        if (userId == null) return RedirectToAction("Login", "Account");

        var item = await _db.UserGames.FindAsync(id);
        if (item == null) return NotFound();

        if (!User.IsInRole("Admin") && item.UserId != userId.Value) return Forbid();

        await LoadGames();
        LoadStatuses();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserGame model)
    {
        var userId = CurrentUserId();
        if (userId == null) return RedirectToAction("Login", "Account");

        if (id != model.Id) return NotFound();

        await LoadGames();
        LoadStatuses();

        if (!ModelState.IsValid) return View(model);

        var item = await _db.UserGames.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();

        if (!User.IsInRole("Admin") && item.UserId != userId.Value) return Forbid();

        var oldRating = item.Rating;
        var oldReview = item.ReviewText;

        item.GameId = model.GameId;
        item.Status = string.IsNullOrWhiteSpace(model.Status) ? "Playing" : model.Status.Trim();
        item.Rating = model.Rating;
        item.ReviewText = string.IsNullOrWhiteSpace(model.ReviewText) ? null : model.ReviewText.Trim();

        var hasReview = item.Rating.HasValue || !string.IsNullOrWhiteSpace(item.ReviewText);
        item.ReviewedAt = hasReview ? DateTime.UtcNow : null;

        var reviewChanged = oldRating != item.Rating || (oldReview ?? "") != (item.ReviewText ?? "");
        if (!User.IsInRole("Admin") && reviewChanged)
        {
            item.IsApproved = false;
            item.ApprovedAt = null;
        }

        try
        {
            await _db.SaveChangesAsync();
            TempData["Message"] = "Saved.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Save failed (maybe duplicate game).");
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var userId = CurrentUserId();
        if (userId == null) return RedirectToAction("Login", "Account");

        var item = await _db.UserGames
            .Include(x => x.Game)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item == null) return NotFound();

        if (!User.IsInRole("Admin") && item.UserId != userId.Value) return Forbid();

        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = CurrentUserId();
        if (userId == null) return RedirectToAction("Login", "Account");

        var item = await _db.UserGames.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return RedirectToAction(nameof(Index));

        if (!User.IsInRole("Admin") && item.UserId != userId.Value) return Forbid();

        _db.UserGames.Remove(item);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Deleted.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Pending()
    {
        var items = await _db.UserGames
            .Include(x => x.User)
            .Include(x => x.Game)
            .Where(x => !x.IsApproved && (x.Rating != null || x.ReviewText != null))
            .OrderByDescending(x => x.ReviewedAt)
            .AsNoTracking()
            .ToListAsync();

        return View(items);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var item = await _db.UserGames.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();

        item.IsApproved = true;
        item.ApprovedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        TempData["Message"] = "Approved.";
        return RedirectToAction(nameof(Pending));
    }
}

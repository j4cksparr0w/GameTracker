using GameTracker.Business.Dtos;
using GameTracker.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Controllers;

public class GamesController : Controller
{
    private const int PageSize = 10;
    private readonly IGameService _games;


    public GamesController(IGameService games)
    {
        _games = games;
    }

    private async Task LoadGameTypes()
    {
        var types = await _games.GetGameTypesAsync();
        ViewBag.GameTypes = types
            .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name })
            .ToList();
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? q, int? gameTypeId, int page = 1)
    {
        var result = await _games.SearchAsync(q, gameTypeId, page, PageSize);

        ViewBag.Q = q;
        ViewBag.GameTypeId = gameTypeId;
        ViewBag.Page = result.Page;
        ViewBag.TotalPages = result.TotalPages;

        await LoadGameTypes();
        return View(result.Items);
    }

    [AllowAnonymous]
    public async Task<IActionResult> List(string? q, int? gameTypeId, int page = 1)
    {
        var result = await _games.SearchAsync(q, gameTypeId, page, PageSize);

        ViewBag.Page = result.Page;
        ViewBag.TotalPages = result.TotalPages;

        return PartialView("_GamesList", result.Items);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var game = await _games.GetByIdAsync(id);
        if (game == null) return NotFound();

        var reviews = await _games.GetApprovedReviewsAsync(id);
        ViewBag.Reviews = reviews;

        var rated = reviews.Where(x => x.Rating.HasValue).Select(x => x.Rating!.Value).ToList();
        ViewBag.RatingsCount = rated.Count;
        ViewBag.AvgRating = rated.Count == 0 ? (double?)null : rated.Average();

        return View(game);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadGameTypes();
        return View(new GameUpsertDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(GameUpsertDto model)
    {
        await LoadGameTypes();
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _games.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _games.GetForEditAsync(id);
        if (model == null) return NotFound();

        await LoadGameTypes();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, GameUpsertDto model)
    {
        if (id != model.Id) return NotFound();

        await LoadGameTypes();
        if (!ModelState.IsValid) return View(model);

        try
        {
            var ok = await _games.UpdateAsync(id, model);
            if (!ok) return NotFound();

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var game = await _games.GetByIdAsync(id);
        if (game == null) return NotFound();
        return View(game);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _games.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
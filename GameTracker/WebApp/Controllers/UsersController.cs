using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly GameTrackerDbContext _db;

    public UsersController(GameTrackerDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var users = await _db.Users
            .OrderBy(u => u.Username)
            .AsNoTracking()
            .ToListAsync();

        return View(users);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        var activities = await _db.UserGames
            .Include(x => x.Game)
            .Where(x => x.UserId == id)
            .OrderByDescending(x => x.ReviewedAt)
            .ThenBy(x => x.Game.Name)
            .AsNoTracking()
            .ToListAsync();

        ViewBag.Activities = activities;
        return View(user);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Controllers;

[Authorize]
[Authorize(Roles = "Admin")]
public class LogsController : Controller
{
    private readonly GameTrackerDbContext _db;
    private const int PageSize = 20;

    public LogsController(GameTrackerDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q, string? level, int page = 1)
    {
        if (page < 1) page = 1;

        var query = _db.Logs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(level))
        {
            level = level.Trim();
            query = query.Where(x => x.Level == level);
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(x => x.Message.Contains(q));
        }

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await query
            .OrderByDescending(x => x.Timestamp)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .AsNoTracking()
            .ToListAsync();

        ViewBag.Q = q;
        ViewBag.Level = level;
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.Total = total;

        return View(items);
    }
}
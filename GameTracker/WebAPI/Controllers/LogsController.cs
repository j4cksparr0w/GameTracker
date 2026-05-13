using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;

namespace WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/logs")]
public class LogsController : ControllerBase
{
    private readonly GameTrackerDbContext _db;

    public LogsController(GameTrackerDbContext db) => _db = db;

    [HttpGet("get/{n:int}")]
    public async Task<IActionResult> GetLast(int n)
    {
        if (n <= 0) return BadRequest("n must be > 0");

        var logs = await _db.Logs
            .OrderByDescending(l => l.Timestamp)
            .Take(n)
            .ToListAsync();

        return Ok(logs);
    }

    [HttpGet("count")]
    public async Task<IActionResult> Count()
    {
        var total = await _db.Logs.CountAsync();
        return Ok(total);
    }
}

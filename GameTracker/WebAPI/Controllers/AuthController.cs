using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers;

public record RegisterRequest(string Username, string Email, string Password, string RepeatPassword, string? FirstName, string? LastName, string? Phone);
public record LoginRequest(string Username, string Password);
public record ChangePasswordRequest(string OldPassword, string NewPassword, string RepeatNewPassword);

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly GameTrackerDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(GameTrackerDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    private static string Sha256Hex(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private string CreateToken(User user)
    {
        var key = _config["Jwt:Key"] ?? "";
        var issuer = _config["Jwt:Issuer"] ?? "";
        var audience = _config["Jwt:Audience"] ?? "";
        var expMinutes = int.TryParse(_config["Jwt:ExpiresMinutes"], out var m) ? m : 60;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role ?? "User"),
            new Claim(ClaimTypes.Email, user.Email ?? "")
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Missing required fields.");

        if (req.Password != req.RepeatPassword)
            return BadRequest("Passwords do not match.");

        var exists = await _db.Users.AnyAsync(u => u.Username == req.Username);
        if (exists) return BadRequest("Username already exists.");

        var user = new User
        {
            Username = req.Username.Trim(),
            Email = req.Email.Trim(),
            PasswordHash = Sha256Hex(req.Password),
            Role = "User",
            FirstName = req.FirstName,
            LastName = req.LastName,
            Phone = req.Phone
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { ok = true });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        if (user == null) return Unauthorized();

        if (user.PasswordHash != Sha256Hex(req.Password)) return Unauthorized();

        var token = CreateToken(user);
        return Ok(new { token, username = user.Username, role = user.Role });
    }

    [Authorize]
    [HttpPost("changepassword")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest req)
    {
        if (req.NewPassword != req.RepeatNewPassword)
            return BadRequest("Passwords do not match.");

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        if (user.PasswordHash != Sha256Hex(req.OldPassword))
            return BadRequest("Old password is incorrect.");

        user.PasswordHash = Sha256Hex(req.NewPassword);
        await _db.SaveChangesAsync();

        return Ok(new { ok = true });
    }
}

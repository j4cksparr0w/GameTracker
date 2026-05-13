using AutoMapper;
using GameTracker.Business.Dtos;
using GameTracker.Data;
using GameTracker.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameTracker.Business.Services;

public class GameService : IGameService
{
    private readonly GameTrackerDbContext _db;
    private readonly IMapper _mapper;

    public GameService(GameTrackerDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<GameDto>> SearchAsync(string? q, int? gameTypeId, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var query = _db.Games.AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(g => g.Name.Contains(q) || g.Description.Contains(q));
        }

        if (gameTypeId.HasValue && gameTypeId.Value > 0)
            query = query.Where(g => g.GameTypeId == gameTypeId.Value);

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await query
            .Include(g => g.GameType)
            .OrderBy(g => g.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync();

        return new PagedResult<GameDto>
        {
            Items = _mapper.Map<List<GameDto>>(items),
            Page = page,
            TotalPages = totalPages,
            TotalCount = total
        };
    }

    public async Task<GameDto?> GetByIdAsync(int id)
    {
        var item = await _db.Games
            .Include(g => g.GameType)
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id);

        return item == null ? null : _mapper.Map<GameDto>(item);
    }

    public async Task<GameUpsertDto?> GetForEditAsync(int id)
    {
        var item = await _db.Games.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);
        return item == null ? null : _mapper.Map<GameUpsertDto>(item);
    }

    public async Task<List<GameTypeDto>> GetGameTypesAsync()
    {
        var items = await _db.GameTypes.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
        return _mapper.Map<List<GameTypeDto>>(items);
    }

    public async Task<int> CreateAsync(GameUpsertDto dto)
    {
        dto.Name = (dto.Name ?? "").Trim();
        dto.Description = (dto.Description ?? "").Trim();
        dto.Developer = (dto.Developer ?? "").Trim();
        dto.CoverImageUrl = string.IsNullOrWhiteSpace(dto.CoverImageUrl) ? null : dto.CoverImageUrl.Trim();

        var entity = _mapper.Map<Game>(dto);
        _db.Games.Add(entity);

        try
        {
            await _db.SaveChangesAsync();
            return entity.Id;
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("Save failed (duplicate name or invalid foreign key).");
        }
    }

    public async Task<bool> UpdateAsync(int id, GameUpsertDto dto)
    {
        var entity = await _db.Games.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Name = (dto.Name ?? "").Trim();
        entity.Description = (dto.Description ?? "").Trim();
        entity.Developer = (dto.Developer ?? "").Trim();
        entity.ReleaseDate = dto.ReleaseDate;
        entity.MetacriticScore = dto.MetacriticScore;
        entity.CoverImageUrl = string.IsNullOrWhiteSpace(dto.CoverImageUrl) ? null : dto.CoverImageUrl.Trim();
        entity.GameTypeId = dto.GameTypeId;

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("Save failed (duplicate name or invalid foreign key).");
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Games.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        _db.Games.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<GameReviewDto>> GetApprovedReviewsAsync(int gameId)
    {
        var items = await _db.UserGames
            .Include(x => x.User)
            .Where(x => x.GameId == gameId && x.IsApproved && (x.Rating != null || x.ReviewText != null))
            .OrderByDescending(x => x.ReviewedAt)
            .AsNoTracking()
            .ToListAsync();

        return items.Select(x => new GameReviewDto
        {
            Username = x.User.Username,
            Rating = x.Rating,
            ReviewText = x.ReviewText,
            ReviewedAt = x.ReviewedAt
        }).ToList();
    }
}
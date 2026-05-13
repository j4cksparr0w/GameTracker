using GameTracker.Business.Dtos;

namespace GameTracker.Business.Services;

public interface IGameService
{
    Task<PagedResult<GameDto>> SearchAsync(string? q, int? gameTypeId, int page, int pageSize);
    Task<GameDto?> GetByIdAsync(int id);
    Task<GameUpsertDto?> GetForEditAsync(int id);
    Task<List<GameTypeDto>> GetGameTypesAsync();
    Task<int> CreateAsync(GameUpsertDto dto);
    Task<bool> UpdateAsync(int id, GameUpsertDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<GameReviewDto>> GetApprovedReviewsAsync(int gameId);
}
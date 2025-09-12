using GameSearchAPI.Models;

namespace GameSearchAPI.Interfaces
{
    public interface IGameRecommendationService
    {
        Task<List<GameRecommendation>> GetAllAsync();
        Task<GameRecommendation> GetByIdAsync(Guid id);
        Task<GameRecommendation> AddAsync(GameRecommendation game);
    }
}

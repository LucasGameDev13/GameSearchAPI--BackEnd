using GameSearchAPI.Models;

namespace GameSearchAPI.Interfaces
{
    public interface IGameDatabaseService
    {
        Task<List<GameEntity>> GetAllAsync();
        Task<GameEntity> AddAsync(GameEntity game);
    }
}

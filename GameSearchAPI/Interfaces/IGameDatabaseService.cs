using GameSearchAPI.DTOs;
using GameSearchAPI.Models;

namespace GameSearchAPI.Interfaces
{
    public interface IGameDatabaseService
    {
        Task<List<GameResponseDto>> GetAllGamesSaved();
        Task<GameResponseDto> SaveGameInfos(GameEntity game);
    }
}

using GameSearchAPI.DTOs;

namespace GameSearchAPI.Interfaces
{
    public interface IExternalGameApiService
    {
        Task<GameResponseDto> GetRandomGame();
        Task<GameResponseDto> GetGameByFilter(GameRequestDto filters);
    }
}

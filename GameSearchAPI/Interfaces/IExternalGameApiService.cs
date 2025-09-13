using GameSearchAPI.DTOs;

namespace GameSearchAPI.Interfaces
{
    public interface IExternalGameApiService
    {
        Task<ExternalGameDto> GetOneGameAsync();
    }
}

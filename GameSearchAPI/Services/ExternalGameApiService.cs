using GameSearchAPI.DTOs;
using GameSearchAPI.Interfaces;
using GameSearchAPI.Models;
using System.Text.Json;

namespace GameSearchAPI.Services
{
    public class ExternalGameApiService : IExternalGameApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IGameDatabaseService _databaseService;

        public ExternalGameApiService(HttpClient httpClient, IGameDatabaseService databaseService)
        {
            _httpClient = httpClient;
            _databaseService = databaseService;
        }

        public async Task<GameResponseDto> GetRandomGame()
        {

            // Getting a random game from the external API

            var response = await _httpClient.GetAsync("games");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var games = JsonSerializer.Deserialize<List<ExternalGameDto>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (games == null || !games.Any())
                return null;

            var randomGame = games[new Random().Next(games.Count)];

            var entity = new GameEntity
            {
                ExternalGameId = randomGame.Id,
                Title = randomGame.Title,
                Genre = randomGame.Genre,
                Platform = randomGame.Platform,
                RamMemory = randomGame.RamMemory,
                GameUrl = randomGame.GameUrl
            };

            return await _databaseService.SaveGameInfos(entity);
        }

        public async Task<GameResponseDto> GetGameByFilter(GameRequestDto filters)
        {
            // Getting a game from the external API based on filters

            var response = await _httpClient.GetAsync("games");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var games = JsonSerializer.Deserialize<List<ExternalGameDto>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (games == null || !games.Any())
                return null;

            var filteredGames = games
                .Where(g => filters.Genres.Contains(g.Genre, StringComparer.OrdinalIgnoreCase))
                .Where(g => string.IsNullOrEmpty(filters.Platform) || g.Platform.Contains(filters.Platform, StringComparison.OrdinalIgnoreCase))
                .Where(g => !filters.RamMemory.HasValue || g.RamMemory <= filters.RamMemory.Value)
                .ToList();

            if (!filteredGames.Any())
                return null;

            var selectedGame = filteredGames[new Random().Next(filteredGames.Count)];

            var entity = new GameEntity
            {
                ExternalGameId = selectedGame.Id,
                Title = selectedGame.Title,
                Genre = selectedGame.Genre,
                Platform = selectedGame.Platform,
                RamMemory = selectedGame.RamMemory,
                GameUrl = selectedGame.GameUrl
            };

            return await _databaseService.SaveGameInfos(entity);

        }
    }
}

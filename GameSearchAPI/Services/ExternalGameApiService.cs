using GameSearchAPI.DTOs;
using GameSearchAPI.Interfaces;
using System.Text.Json;

namespace GameSearchAPI.Services
{
    public class ExternalGameApiService : IExternalGameApiService
    {
        private readonly HttpClient _httpClient;

        public ExternalGameApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ExternalGameDto> GetOneGameAsync()
        {
            var response = await _httpClient.GetAsync("games"); 

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            var games = JsonSerializer.Deserialize<List<ExternalGameDto>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (games == null || !games.Any())
                return null;

            var random = new Random();
            return games[random.Next(games.Count)];
        }
    }
}

using GameSearchAPI.DTOs;
using GameSearchAPI.Interfaces;
using GameSearchAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameSearchAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
     public class GameExternalController : ControllerBase
    {
        private readonly IExternalGameApiService _externalService;
        private readonly IGameDatabaseService _databaseService;

        public GameExternalController(IExternalGameApiService externalService, IGameDatabaseService databaseService)
        {
            _externalService = externalService;
            _databaseService = databaseService;
        }

        [HttpGet("Recommend")]
        public async Task<IActionResult> GetOneGame()
        {
            var externalGame = await _externalService.GetOneGameAsync();

            if (externalGame == null)
                return NotFound("Nenhum jogo encontrado na API externa.");

            var entity = new GameEntity
            {
                ExternalGameId = externalGame.Id,
                Title = externalGame.Title,
                Genre = externalGame.Genre,
                Platform = externalGame.Platform,
                RamMemory = externalGame.RamMemory,
                GameUrl = externalGame.GameUrl
            };

            var _saveGameEntity = await _databaseService.AddAsync(entity);

            var response = new GameResponseDto
            {
                Title = _saveGameEntity.Title,
                Genre = _saveGameEntity.Genre,
                Platform = _saveGameEntity.Platform,
                GameUrl = _saveGameEntity.GameUrl,
                RecommendationDate = _saveGameEntity.RecommendationDate
            };

            return Ok(response);
        }
    }
}

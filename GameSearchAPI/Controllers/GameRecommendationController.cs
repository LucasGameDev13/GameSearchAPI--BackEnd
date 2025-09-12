using GameSearchAPI.Interfaces;
using GameSearchAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameSearchAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameRecommendationController : Controller
    {
        private readonly IGameRecommendationService _service;

        public GameRecommendationController(IGameRecommendationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var games = await _service.GetAllAsync();
            return Ok(games);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var game = await _service.GetByIdAsync(id);
            if (game == null) return NotFound();
            return Ok(game);
        }

        [HttpPost]
        public async Task<IActionResult> Add(GameRecommendation game)
        {
            if (string.IsNullOrWhiteSpace(game.Title) || string.IsNullOrWhiteSpace(game.Genre))
                return BadRequest("Título e gênero são obrigatórios.");

            var addedGame = await _service.AddAsync(game);
            return CreatedAtAction(nameof(GetById), new { id = addedGame.Id }, addedGame);
        }
    }
}

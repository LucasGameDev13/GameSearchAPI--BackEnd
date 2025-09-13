using GameSearchAPI.DTOs;
using GameSearchAPI.Interfaces;
using GameSearchAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameSearchAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameDatabaseController : Controller
    {
        private readonly IGameDatabaseService _service;

        public GameDatabaseController(IGameDatabaseService service)
        {
            _service = service;
        }

        //This method will return all the games I've saves
        [HttpGet]
        public async Task<IActionResult> GetAllGames()
        {
            var games = await _service.GetAllAsync();

            var response = games.Select(g => new GameResponseDto
            {
                Title = g.Title,
                Genre = g.Genre,
                Platform = g.Platform,
                RamMemory = g.RamMemory,
                GameUrl = g.GameUrl,
                RecommendationDate = g.RecommendationDate
            }); 

            return Ok(response);
        }
    }
}

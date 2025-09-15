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

        [HttpGet]
        public async Task<IActionResult> GetAllGames()
        {
            try
            {
                var games = await _service.GetAllGamesSaved();

                return Ok(games);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Sorry, an error occurred while processing your request: {ex.Message}");
            }
        }
    }
}

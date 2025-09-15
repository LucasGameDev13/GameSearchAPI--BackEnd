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

        public GameExternalController(IExternalGameApiService externalService)
        {
            _externalService = externalService;
        }



        [HttpGet("Recommend")]
        public async Task<IActionResult> GetOneGame()
        {
            try
            {
                var game = await _externalService.GetRandomGame();
                if (game == null) return NotFound("Sorry, any game was found!!!");
                return Ok(game);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sorry, an error occurred while processing your request: {ex.Message}");
            }
        }



        [HttpPost("Search")]
        public async Task<IActionResult> GetGameByFilters([FromBody] GameRequestDto filters)
        {
            try
            {
                if (filters.Genres == null || !filters.Genres.Any(g => !string.IsNullOrWhiteSpace(g)))
                    return BadRequest("Please enter at least one valid game genre!!!");

                var game = await _externalService.GetGameByFilter(filters);
                if (game == null) return NotFound("No games found for the given filters!!!");

                return Ok(game);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Sorry, an error occurred while processing your request: {ex.Message}");
            }
        }

    }

}
    


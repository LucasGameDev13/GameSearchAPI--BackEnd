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
            var game = await _externalService.GetRandomGame();
            if (game == null) return NotFound("Nenhum jogo encontrado na API externa.");
            return Ok(game);
        }



        [HttpPost("Search")]
        public async Task<IActionResult> GetGameByFilters([FromBody] GameRequestDto filters)
        {
            if (filters.Genres == null || !filters.Genres.Any(g => !string.IsNullOrWhiteSpace(g)))
                return BadRequest("É necessário informar pelo menos um gênero válido.");

            var game = await _externalService.GetGameByFilter(filters);
            if (game == null) return NotFound("Nenhum jogo encontrado para os filtros informados.");

            return Ok(game);
        }

    }

}
    


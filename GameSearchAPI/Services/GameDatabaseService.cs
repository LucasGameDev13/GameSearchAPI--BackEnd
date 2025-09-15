using GameSearchAPI.Data;
using GameSearchAPI.DTOs;
using GameSearchAPI.Interfaces;
using GameSearchAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GameSearchAPI.Services
{
    public class GameDatabaseService : IGameDatabaseService
    {
        private readonly GameDbContext _context;

        public GameDatabaseService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<List<GameResponseDto>> GetAllGamesSaved()
        {
            //Return all games saved in the database into a list

            return await _context.GameEntities
               .Select(g => new GameResponseDto
               {
                   Title = g.Title,
                   Genre = g.Genre,
                   Platform = g.Platform,
                   RamMemory = g.RamMemory,
                   GameUrl = g.GameUrl,
                   RecommendationDate = g.RecommendationDate
               })
               .ToListAsync();
        }


        public async Task<GameResponseDto> SaveGameInfos(GameEntity game)
        {
            //Saving the game to the database

            _context.GameEntities.Add(game);
            await _context.SaveChangesAsync();

            return new GameResponseDto
            {
                Title = game.Title,
                Genre = game.Genre,
                Platform = game.Platform,
                RamMemory = game.RamMemory,
                GameUrl = game.GameUrl,
                RecommendationDate = game.RecommendationDate
            };
        }


    }
}

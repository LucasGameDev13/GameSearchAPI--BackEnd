using GameSearchAPI.Data;
using GameSearchAPI.Interfaces;
using GameSearchAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GameSearchAPI.Services
{
    public class GameRecommendationService : IGameRecommendationService
    {
        private readonly GameDbContext _context;

        public GameRecommendationService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<GameRecommendation> AddAsync(GameRecommendation game)
        {
            _context.GameRecommendations.Add(game);
            await _context.SaveChangesAsync();
            return game;
        }

        public async Task<List<GameRecommendation>> GetAllAsync()
        {
            return await _context.GameRecommendations.ToListAsync();
        }

        public async Task<GameRecommendation> GetByIdAsync(Guid id)
        {
            return await _context.GameRecommendations.FirstOrDefaultAsync(g => g.Id == id);
        }
    }
}

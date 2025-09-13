using GameSearchAPI.Data;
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

        public async Task<List<GameEntity>> GetAllAsync()
        {
            return await _context.GameEntities.ToListAsync();
        }


        public async Task<GameEntity> AddAsync(GameEntity game)
        {
            _context.GameEntities.Add(game);
            await _context.SaveChangesAsync();
            return game;
        }
    }
}

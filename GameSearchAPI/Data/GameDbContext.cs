using GameSearchAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GameSearchAPI.Data
{
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options) : base (options)
        {

        }
        public DbSet<GameRecommendation> GameRecommendations { get; set; }
    }
}

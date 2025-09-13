using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameSearchAPI.Models
{
    [Table("GameEntity")]
    public class GameEntity
    {
        [Key]
        public Guid Id { get; set; }
        public int ExternalGameId { get; set; }

        [MaxLength(400)]
        public string Title { get; set; }
        [MaxLength(200)]
        public string Genre { get; set; }
        [MaxLength(200)]
        public string Platform { get; set; }
        public double RamMemory { get; set; }
        public DateTime RecommendationDate { get; set; }
        [MaxLength(400)]
        public string GameUrl { get; set; }

        public GameEntity()
        {
            this.Id = Guid.NewGuid();
            RecommendationDate = DateTime.UtcNow;
        }
    }
}

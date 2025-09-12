using System.ComponentModel.DataAnnotations;

namespace GameSearchAPI.Models
{
    public class GameRecommendation
    {
        [Key]
        public Guid Id { get; set; }
        [MaxLength(200)]
        public string Title { get; set; }
        [MaxLength(200)]
        public string Genre { get; set; }
        [MaxLength(200)]
        public string Platform { get; set; }
        public DateTime RecommendationDate { get; set; }
        [MaxLength(300)]
        public string GameUrl { get; set; }

        public GameRecommendation()
        {
            this.Id = Guid.NewGuid();
            RecommendationDate = DateTime.UtcNow;
        }
    }
}

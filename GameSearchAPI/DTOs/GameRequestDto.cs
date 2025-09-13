namespace GameSearchAPI.DTOs
{
    public class GameRequestDto
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Platform { get; set; }
        public string GameUrl { get; set; }
        public DateTime RecommendationDate { get; set; } 
    }
}

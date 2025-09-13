namespace GameSearchAPI.DTOs
{
    public class GameResponseDto
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Platform { get; set; }
        public string GameUrl { get; set; }
        public double RamMemory { get; set; }
        public DateTime RecommendationDate { get; set; }
    }
}

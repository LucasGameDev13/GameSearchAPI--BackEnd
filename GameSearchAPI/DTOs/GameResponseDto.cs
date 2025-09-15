namespace GameSearchAPI.DTOs
{
    public class GameResponseDto
    {
        // Properties representing the game details to be returned in the response
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Platform { get; set; }
        public string GameUrl { get; set; }
        public double RamMemory { get; set; }
        public DateTime RecommendationDate { get; set; }
    }
}

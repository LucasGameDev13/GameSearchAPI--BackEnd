using System.Text.Json.Serialization;

namespace GameSearchAPI.DTOs
{
    // DTO que representa um jogo retornado pela API externa
    public class ExternalGameDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("genre")]
        public string Genre { get; set; }

        [JsonPropertyName("platform")]
        public string Platform { get; set; }
        public double RamMemory { get; set; }

        [JsonPropertyName("game_url")]
        public string GameUrl { get; set; }
    }
}




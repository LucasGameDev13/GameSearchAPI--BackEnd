using System.Text.Json.Serialization;

namespace GameSearchAPI.DTOs
{
    public class ExternalGameDto
    {

        // The properties' names should match the JSON response from the external API

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("genre")]
        public string Genre { get; set; }

        [JsonPropertyName("platform")]
        public string Platform { get; set; }
        public double RamMemory { get; set; } // Doesn't have the info on the external API, will be set later (Game recomendations Coming Soon)

        [JsonPropertyName("game_url")]
        public string GameUrl { get; set; }
    }
}




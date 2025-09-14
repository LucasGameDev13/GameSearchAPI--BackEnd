using System.ComponentModel.DataAnnotations;

namespace GameSearchAPI.DTOs
{
    public class GameRequestDto
    {
        public List<string> Genres { get; set; } = new List<string>();
        public string? Platform { get; set; }
        public double? RamMemory { get; set; }
    }
}

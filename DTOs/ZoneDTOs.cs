namespace CyberCafe.API.DTOs
{
    public class ZoneDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ZoneType { get; set; } = string.Empty; 
        public decimal PricePerHour { get; set; }
        public bool IsAvailable { get; set; }
        public string? ImageUrl { get; set; }
        public string[]? Features { get; set; } 
    }
}

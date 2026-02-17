using System;

namespace CyberCafe.API.Models
{
    public class MenuItem : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = "coffee"; 
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}

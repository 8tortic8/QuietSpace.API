using System;
using System.Collections.Generic;

namespace CyberCafe.API.Models
{
    public class Zone : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ZoneType { get; set; } = "work"; 
        public decimal PricePerHour { get; set; } = 150m;
        public bool IsAvailable { get; set; } = true;
        public string? ImageUrl { get; set; }
        public string? Features { get; set; } 

        public List<Booking> Bookings { get; set; } = new();
    }
}

using System;

namespace CyberCafe.API.Models
{
    public class Booking : BaseModel
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int ZoneId { get; set; } 
        public Zone Zone { get; set; } = null!; 

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Active"; 
    }
}

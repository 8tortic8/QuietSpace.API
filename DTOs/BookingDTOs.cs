using System;
using System.ComponentModel.DataAnnotations;

namespace CyberCafe.API.DTOs
{
    public class CreateBookingDto
    {
        [Required]
        public int ZoneId { get; set; } 

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }
    }

    public class BookingResponseDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string ZoneName { get; set; } = string.Empty; 
        public string ZoneType { get; set; } = string.Empty; 
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
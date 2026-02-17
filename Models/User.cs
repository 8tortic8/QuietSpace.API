using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;

namespace CyberCafe.API.Models
{
    public class User : BaseModel
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; } 
        public string PasswordHash { get; set; } = string.Empty;
        public decimal Balance { get; set; } = 0;
        public string Role { get; set; } = "User"; 

        public List<Booking> Bookings { get; set; } = new();
        public List<UserSubscription> Subscriptions { get; set; } = new(); 
    }
}

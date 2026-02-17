using System;
using System.Collections.Generic;

namespace CyberCafe.API.Models
{
    public class SubscriptionPlan : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PlanType { get; set; } = "hourly"; 
        public decimal Price { get; set; }
        public int? DurationHours { get; set; }
        public int? DurationDays { get; set; }
        public string? Features { get; set; } 
        public bool IsActive { get; set; } = true;

        public List<UserSubscription> UserSubscriptions { get; set; } = new();
    }
}

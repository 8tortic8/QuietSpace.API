using System;

namespace CyberCafe.API.Models
{
    public class UserSubscription : BaseModel
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int PlanId { get; set; }
        public SubscriptionPlan Plan { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Active"; 
    }
}

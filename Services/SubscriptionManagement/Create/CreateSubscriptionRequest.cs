using SubscriptionsAPI.Enums;

namespace SubscriptionsAPI.Services.SubscriptionManagement.Create
{
    public class CreateSubscriptionRequest
    {
        public string Name { get; set; }

        public SubscriptionType Type { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public SubscriptionStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

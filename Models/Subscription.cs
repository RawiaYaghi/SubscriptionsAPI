using SubscriptionsAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace SubscriptionsAPI.Models
{
    public class Subscription
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public SubscriptionType Type { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public SubscriptionStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

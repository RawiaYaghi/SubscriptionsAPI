using SubscriptionsAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace SubscriptionsAPI.Services.SubscriptionManagement.Update
{
    public class UpdateSubscriptionRequest
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Type is required.")]

        public SubscriptionType Type { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]

        public decimal Price { get; set; }
        [Range(1, 3650, ErrorMessage = "Duration Days must be at least 1.")]

        public int DurationDays { get; set; }
        public SubscriptionStatus Status { get; set; }
    }
}

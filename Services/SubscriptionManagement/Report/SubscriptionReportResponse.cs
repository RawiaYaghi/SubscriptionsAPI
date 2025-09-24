using SubscriptionsAPI.Enums;

namespace SubscriptionsAPI.Services.SubscriptionManagement.Report
{

    public class SubscriptionReportResponse
    {
        public int TotalSubscriptions { get; set; }
        public IEnumerable<TypeCount> ByType { get; set; } = [];
        public IEnumerable<StatusCount> ByStatus { get; set; } = [];
    }

    public class TypeCount
    {
        public SubscriptionType Type { get; set; }
        public int Count { get; set; }
    }

    public class StatusCount
    {
        public SubscriptionStatus Status { get; set; }
        public int Count { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc;
using SubscriptionsAPI.Enums;
using SubscriptionsAPI.Pagination;

namespace SubscriptionsAPI.Services.SubscriptionManagement.GetAll
{
    public class GetAllSubscriptionRequest : PaginationSpecifications
    {

        public SubscriptionStatus? Status { get; set; }


        public SubscriptionType? Type { get; set; }


    }
}

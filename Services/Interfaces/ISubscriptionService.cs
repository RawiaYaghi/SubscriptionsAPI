using SubscriptionsAPI.Models;
using SubscriptionsAPI.Pagination;
using SubscriptionsAPI.Services.SubscriptionManagement;
using SubscriptionsAPI.Services.SubscriptionManagement.Create;
using SubscriptionsAPI.Services.SubscriptionManagement.GetAll;
using SubscriptionsAPI.Services.SubscriptionManagement.Report;
using SubscriptionsAPI.Services.SubscriptionManagement.Update;

namespace SubscriptionsAPI.Services.Interfaces
{
    public interface ISubscriptionService
    {
        Task<SubscriptionDTO> Create(CreateSubscriptionRequest request);
        Task<EnhancedPaginator<GetAllSubscriptionResponse>> GetAll(GetAllSubscriptionRequest request);

        Task<SubscriptionDTO?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(UpdateSubscriptionRequest request);
        Task<SubscriptionReportResponse> GenerateReportAsync();

    }
}

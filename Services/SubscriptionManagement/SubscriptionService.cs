using Microsoft.EntityFrameworkCore;
using SubscriptionsAPI.Data;
using SubscriptionsAPI.Models;
using SubscriptionsAPI.Pagination;
using SubscriptionsAPI.Services.Interfaces;
using SubscriptionsAPI.Services.SubscriptionManagement.Create;
using SubscriptionsAPI.Services.SubscriptionManagement.GetAll;
using SubscriptionsAPI.Services.SubscriptionManagement.Report;
using SubscriptionsAPI.Services.SubscriptionManagement.Update;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SubscriptionsAPI.Services.SubscriptionManagement
{
    public class SubscriptionService : ISubscriptionService
    {

        private readonly SubscriptionDbContext _context;
        private readonly ILogger<SubscriptionService> _logger;

        public SubscriptionService(SubscriptionDbContext context, ILogger<SubscriptionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SubscriptionDTO> Create(CreateSubscriptionRequest request)
        {
            var subscription = new Subscription
            {
                Name = request.Name,
                Type = request.Type,
                Price = request.Price,
                DurationDays = request.DurationDays,
                Status = request.Status,
                CreatedAt = request.CreatedAt
            };

            try
            {
                _context.Subscriptions.Add(subscription);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating subscription with ID {Id}", subscription.Id);

            }


            return new SubscriptionDTO
            {
                Id = subscription.Id,
                Name = subscription.Name,
                Type = subscription.Type,
                Price = subscription.Price,
                DurationDays = subscription.DurationDays,
                Status = subscription.Status,
                CreatedAt = subscription.CreatedAt
            };

        }

        public async Task<EnhancedPaginator<GetAllSubscriptionResponse>> GetAll(GetAllSubscriptionRequest request)
        {

            var query = _context.Subscriptions.AsQueryable();

            if (request.Status.HasValue)
                query = query.Where(s => s.Status == request.Status.Value);

            if (request.Type.HasValue)
                query = query.Where(s => s.Type == request.Type.Value);

            var recordsFilteredCount = await query.CountAsync();

            var items = await query
                .OrderBy(s => s.Id)
                .Skip((request.PageNum - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(s => new GetAllSubscriptionResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    Type = s.Type,
                    Price = s.Price,
                    DurationDays = s.DurationDays,
                    Status = s.Status,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();

            var recordsTotal = await _context.Subscriptions.CountAsync();

            return new EnhancedPaginator<GetAllSubscriptionResponse>
            {
                Data = items,
                RecordsFilteredCount = recordsFilteredCount,
                RecordsTotal = recordsTotal,
                Limit = request.PageSize
            };
        }


        public async Task<SubscriptionDTO?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Fetching subscription with ID {Id}", id);

            var dto = await _context.Subscriptions
                .Where(s => s.Id == id)
                .Select(s => new SubscriptionDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    Type = s.Type,
                    Price = s.Price,
                    DurationDays = s.DurationDays,
                    Status = s.Status,
                    CreatedAt = s.CreatedAt
                })
                .FirstOrDefaultAsync();

            return dto;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting subscription with ID {Id}", id);

            var sub = await _context.Subscriptions.FindAsync(id);
            if (sub == null)
            {
                return false;
            }
            try
            {
                _context.Subscriptions.Remove(sub);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting subscription with ID {Id}", id);
                throw;

            }
        }

        public async Task UpdateAsync(UpdateSubscriptionRequest request)
        {
            _logger.LogInformation("Updating subscription with ID {Id}", request.Id);

            var sub = await _context.Subscriptions.FindAsync(request.Id);
            if (sub == null)
            {
                return;
            }
            try
            {
                sub.Name = request.Name;
                sub.Type = request.Type;
                sub.Price = request.Price;
                sub.DurationDays = request.DurationDays;
                sub.Status = request.Status;


                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating subscription with ID {Id}", request.Id);
                throw;
            }


        }

        public async Task<SubscriptionReportResponse> GenerateReportAsync()
        {
            _logger.LogInformation("Generating subscription report.");

            var total = await _context.Subscriptions.CountAsync();

            var byType = await _context.Subscriptions
                .GroupBy(s => s.Type)
                .Select(g => new TypeCount { Type = g.Key, Count = g.Count() })
                .ToListAsync();

            var byStatus = await _context.Subscriptions
                .GroupBy(s => s.Status)
                .Select(g => new StatusCount { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            return new SubscriptionReportResponse
            {
                TotalSubscriptions = total,
                ByType = byType,
                ByStatus = byStatus
            };
        }
    }
}

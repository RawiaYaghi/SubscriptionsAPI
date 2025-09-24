using Microsoft.EntityFrameworkCore;
using SubscriptionsAPI.Models;
using System;

namespace SubscriptionsAPI.Data
{
    public class SubscriptionDbContext : DbContext
    {
        public SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options) : base(options)
        {

        }

        public DbSet<Subscription> Subscriptions { get; set; }
    }
}

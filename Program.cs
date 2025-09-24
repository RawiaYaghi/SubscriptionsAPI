using Microsoft.EntityFrameworkCore;

using SubscriptionsAPI.Data;
using SubscriptionsAPI.Services.Interfaces;
using SubscriptionsAPI.Services.SubscriptionManagement;
using System;

var builder = WebApplication.CreateBuilder(args);


string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Default connection string is null";

// Add services to the container.

builder.Services.AddDbContext<SubscriptionDbContext>(options =>
{
    options.UseSqlServer(connectionString,
    sqlServerOptions => sqlServerOptions.EnableRetryOnFailure(
        maxRetryCount: 5,
        maxRetryDelay: TimeSpan.FromSeconds(10),
        errorNumbersToAdd: null));
});

builder.Services.AddTransient<ISubscriptionService, SubscriptionService>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

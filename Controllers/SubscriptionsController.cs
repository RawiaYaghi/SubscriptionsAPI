using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SubscriptionsAPI.Data;
using SubscriptionsAPI.Enums;
using SubscriptionsAPI.Models;
using SubscriptionsAPI.Services.Interfaces;
using SubscriptionsAPI.Services.SubscriptionManagement.Create;
using SubscriptionsAPI.Services.SubscriptionManagement.GetAll;
using SubscriptionsAPI.Services.SubscriptionManagement.Update;
using System;

namespace SubscriptionsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;
        public SubscriptionsController(ISubscriptionService subscriptionService)
        {

            _subscriptionService = subscriptionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllSubscriptionRequest request)
        {
            var response = await _subscriptionService.GetAll(request);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var subscription = await _subscriptionService.GetByIdAsync(id);
            return subscription == null ? NotFound() : Ok(subscription);
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateSubscriptionRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var subscription = await _subscriptionService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = subscription.Id }, subscription);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateSubscriptionRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _subscriptionService.UpdateAsync(request);

            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _subscriptionService.DeleteAsync(id);
            if (!isDeleted) return NotFound();

            return NoContent();
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetReport()
        {
            var report = await _subscriptionService.GenerateReportAsync();

            return Ok(report);
        }
    }
}

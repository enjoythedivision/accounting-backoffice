using Accounting.BackOffice.Api.Services;
using Accounting.BackOffice.Api.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Accounting.BackOffice.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("Api")]
    public class MonthlyPaymentController : ControllerBase
    {
        private readonly IMonthlyPaymentService _paymentService;
        private readonly UserManager<IdentityUser> _userManager;

        public MonthlyPaymentController(
            IMonthlyPaymentService paymentService,
            UserManager<IdentityUser> userManager)
        {
            _paymentService = paymentService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetMonthlyPaymentsAsync(Guid clientId, int year)
        {
            await _paymentService.EnsureCurrentYearAsync();
            var payments = await _paymentService.GetMonthlyPaymentsAsync(clientId, year);
            return Ok(payments);
        }

        [HttpGet("{paymentId:guid}/history")]
        public async Task<IActionResult> GetPaymentHistoryAsync(Guid paymentId)
        {
            var history = await _paymentService.GetAuditAsync(paymentId);
            return Ok(history);
        }

        [HttpPatch("{paymentId:guid}")]
        public async Task<IActionResult> UpdatePaymentAsync(
            Guid paymentId,
            UpdatePaymentDto update)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return Unauthorized();

            var actorEmail = user.Email ?? user.UserName;
            if (string.IsNullOrWhiteSpace(actorEmail)) return Unauthorized();

            var result = await _paymentService.UpdatePaymentAsync(
                paymentId,
                update,
                user.Id,
                actorEmail);
            if (result == PaymentUpdateResult.NotFound) return NotFound();
            if (result == PaymentUpdateResult.Conflict) return Conflict();
            return NoContent();
        }

        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdueMonthsAsync()
        {
            var payments = await _paymentService.GetOverduePaymentsAsync();
            return Ok(payments);
        }
    }
}

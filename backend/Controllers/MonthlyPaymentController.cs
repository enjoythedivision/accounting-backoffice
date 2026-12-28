using Accounting.BackOffice.Api.Services;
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
            var payments = await _paymentService.GetMonthlyPaymentsAsync(clientId, year);
            return Ok(payments);
        }

        [HttpGet("{paymentId:guid}/history")]
        public async Task<IActionResult> GetPaymentHistoryAsync(
            Guid paymentId,
            CancellationToken cancellationToken)
        {
            var history = await _paymentService.GetAuditAsync(paymentId, cancellationToken);
            return Ok(history);
        }

        [HttpPatch("{paymentId:guid}")]
        public async Task<IActionResult> TogglePaymentAsync(
            Guid paymentId,
            CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return Unauthorized();

            var actorEmail = user.Email ?? user.UserName;
            if (string.IsNullOrWhiteSpace(actorEmail)) return Unauthorized();

            var isToggled = await _paymentService.TogglePaymentAsync(
                paymentId,
                user.Id,
                actorEmail,
                cancellationToken);
            return isToggled ? NoContent() : NotFound();
        }
    }
}

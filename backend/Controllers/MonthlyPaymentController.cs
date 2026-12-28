using Accounting.BackOffice.Api.Services;
using Microsoft.AspNetCore.Http;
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
        public MonthlyPaymentController(IMonthlyPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMonthlyPaymentsAsync(Guid clientId, int year)
        {
            var payments = await _paymentService.GetMonthlyPaymentsAsync(clientId, year);
            return Ok(payments);
        }

        [HttpPatch("{paymentId:guid}")]
        public async Task<IActionResult> TogglePaymentAsync(Guid paymentId)
        {
            var isToggled = await _paymentService.TogglePaymentAsync(paymentId);
            return isToggled ? NoContent() : NotFound();
        }
    }
}

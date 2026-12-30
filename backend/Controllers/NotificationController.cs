using Accounting.BackOffice.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.BackOffice.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationController : ControllerBase
{
    private readonly IMonthlyPaymentService _paymentService;

    public NotificationController(IMonthlyPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue()
    {
        var payments = await _paymentService.GetOverduePaymentsAsync();
        return Ok(payments);
    }
}
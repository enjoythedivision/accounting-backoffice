using Accounting.BackOffice.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.BackOffice.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IMonthlyPaymentService _paymentService;

    public PaymentsController(IMonthlyPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPayments([FromQuery] int year)
    {
        if (year < 2024 || year > 9999)
        {
            return BadRequest(new { message = "Choose a year from 2024 to 9999." });
        }

        var payments = await _paymentService.GetByYearAsync(year);
        return Ok(payments);
    }
}

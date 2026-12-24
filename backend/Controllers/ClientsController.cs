using Microsoft.AspNetCore.Mvc;

namespace Accounting.BackOffice.Api.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetClients()
    {
        return Ok("Success");
    }
}
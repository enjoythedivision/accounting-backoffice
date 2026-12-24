using Accounting.BackOffice.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.BackOffice.Api.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetClients()
    {
        var clients = await _clientService.GetAllAsync();
        return Ok(clients);
    }
}

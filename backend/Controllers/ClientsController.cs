using Accounting.BackOffice.Api.Services;
using Accounting.BackOffice.Api.Requests;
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

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetClient(Guid id)
    {
        var client = await _clientService.GetByIdAsync(id);
        if (client is null) return NotFound();
        return Ok(client);
    }

    [HttpPost]
    public async Task<IActionResult> CreateClient(ClientRequest request)
    {
        var client = await _clientService.CreateAsync(request);
        return CreatedAtAction(nameof(GetClient), new { id = client.Id }, client);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateClient(Guid id, ClientRequest request)
    {
        var updated = await _clientService.UpdateAsync(id, request);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ArchiveClient(Guid id)
    {
        var archived = await _clientService.ArchiveAsync(id);
        if (!archived) return NotFound();
        return NoContent();
    }
}

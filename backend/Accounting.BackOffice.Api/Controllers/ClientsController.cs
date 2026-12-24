using Accounting.BackOffice.Requests;
using Accounting.BackOffice.Responses;
using Accounting.BackOffice.Models;
using Accounting.BackOffice.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.BackOffice.Controllers;

[Authorize]
[ApiController]
[Route("api/clients")]
public sealed class ClientsController : ControllerBase
{
    private readonly IClientRepository _clientRepository;

    public ClientsController(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var clients = await _clientRepository.GetAllAsync(cancellationToken);
        return Ok(clients.Select(ToResponse).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClientResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetClientByIdAsync(id, cancellationToken);
        return client is null ? NotFound() : Ok(ToResponse(client));
    }

    [HttpPost]
    public async Task<ActionResult<ClientResponse>> Create(
        ClientRequest request,
        CancellationToken cancellationToken)
    {
        var client = new Client
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            MonthlyFee = request.MonthlyFee,
        };

        await _clientRepository.AddAsync(client, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = client.Id }, ToResponse(client));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        ClientRequest request,
        CancellationToken cancellationToken)
    {
        var client = new Client
        {
            Id = id,
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            MonthlyFee = request.MonthlyFee,
        };

        var updated = await _clientRepository.UpdateAsync(client, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken)
    {
        var archived = await _clientRepository.DeleteAsync(id, cancellationToken);
        return archived ? NoContent() : NotFound();
    }

    private static ClientResponse ToResponse(Client client) =>
        new(client.Id, client.FullName, client.Phone, client.Email, client.MonthlyFee, client.IsActive);
}

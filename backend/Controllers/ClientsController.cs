using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.BackOffice.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;
        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClients(bool isActive = true)
        {
            var clients = await _clientService.GetAllAsync(isActive);
            return Ok(clients);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetClientById(Guid id)
        {
            var client = await _clientService.GetByIdAsync(id);
            return client is null ? NotFound() : Ok(client);
        }

        [HttpPost]
        public async Task<IActionResult> CreateClient(CreateClientDto clientDto)
        {
            var createdClient = await _clientService.CreateAsync(clientDto);
            return Created($"/api/clients/{createdClient.Id}", createdClient);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(Guid id, UpdateClientDto clientDto)
        {
            var updatedClient = await _clientService.UpdateAsync(id, clientDto);
            return updatedClient ? NoContent() : NotFound();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> ArchiveClient(Guid id)
        {
            var archivedClient = await _clientService.ArchiveAsync(id);
            return archivedClient ? NoContent() : NotFound();
        }
    }
}

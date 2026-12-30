using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Accounting.BackOffice.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("Api")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;
        private readonly IMonthlyPaymentService _paymentService;
        public ClientsController(IClientService clientService, IMonthlyPaymentService paymentService)
        {
            _clientService = clientService;
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClients(bool isActive = true)
        {
            await _paymentService.EnsureCurrentYearAsync();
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

        [HttpGet("{clientId}/notes")]
        public async Task<IActionResult> GetClientNotes(Guid clientId)
        {
            var notes = await _clientService.GetNotesAsync(clientId);
            return Ok(notes);
        }

        [HttpPost("{clientId}/notes")]
        public async Task<IActionResult> AddClientNote(Guid clientId, CreateNoteDto noteDto)
        {
            var createdNote = await _clientService.AddNoteAsync(clientId, noteDto);
            return createdNote is null ? NotFound() : Created($"/api/clients/{clientId}/notes/{createdNote.Id}", createdNote);
        }

        [HttpDelete("{clientId}/notes/{noteId}")]
        public async Task<IActionResult> DeleteClientNote(Guid clientId, int noteId)
        {
            var deletedNote = await _clientService.DeleteNoteAsync(clientId, noteId);
            return deletedNote ? NoContent() : NotFound();
        }
    }
}

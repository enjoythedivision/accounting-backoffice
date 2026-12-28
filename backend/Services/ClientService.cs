using System;
using Mapster;
using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Repositories;
using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;
    private readonly IMonthlyPaymentService _paymentService;

    public ClientService(IClientRepository clientRepository, IMonthlyPaymentService paymentService)
    {
        _clientRepository = clientRepository;
        _paymentService = paymentService;
    }
    public async Task<List<ClientListDto>> GetAllAsync(bool isActive)
    {
        var clients = await _clientRepository.GetAllAsync(isActive);
        return clients.Adapt<List<ClientListDto>>();
    }

    public async Task<ClientListDto?> GetByIdAsync(Guid id)
    {
        var client = await _clientRepository.GetByIdAsync(id);
        return client?.Adapt<ClientListDto>();
    }

    public async Task<ClientListDto> CreateAsync(CreateClientDto clientDto)
    {
        var client = clientDto.Adapt<Client>();
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Athens");
        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        _paymentService.InitializeBilling(client, DateOnly.FromDateTime(now));

        await _clientRepository.CreateAsync(client);
        return client.Adapt<ClientListDto>();
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateClientDto clientDto)
    {
        var clientToUpdate = await _clientRepository.GetByIdAsync(id);
        if (clientToUpdate is null) return false;
        clientDto.Adapt(clientToUpdate);
        await _clientRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ArchiveAsync(Guid id)
    {
        var clientToDelete = await _clientRepository.GetByIdAsync(id);
        if (clientToDelete is null) return false;
        clientToDelete.IsActive = !clientToDelete.IsActive;
        await _clientRepository.SaveChangesAsync();
        return true;
    }

    public async Task<List<NoteResponseDto>> GetNotesAsync(Guid clientId)
    {
        var notes = await _clientRepository.GetNotesAsync(clientId);
        return notes.Adapt<List<NoteResponseDto>>();
    }

    public async Task<NoteResponseDto?> AddNoteAsync(Guid clientId, CreateNoteDto noteDto)
    {
        var client = await _clientRepository.GetByIdAsync(clientId);
        if (client is null) return null;

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Athens");
        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        var note = noteDto.Adapt<Note>();
        note.CreatedAt = DateOnly.FromDateTime(now);
        note.ClientId = clientId;

        _clientRepository.AddNote(note);
        await _clientRepository.SaveChangesAsync();
        return note.Adapt<NoteResponseDto>();
    }

    public Task<bool> DeleteNoteAsync(Guid clientId, int noteId)
    {
        return _clientRepository.DeleteNoteAsync(clientId, noteId);
    }
}

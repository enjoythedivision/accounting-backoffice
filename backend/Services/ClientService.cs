using System;
using Mapster;
using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Repositories;
using Accounting.BackOffice.Api.Models;
using System.Security.Cryptography.X509Certificates;

namespace Accounting.BackOffice.Api.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;
    public ClientService(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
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
}

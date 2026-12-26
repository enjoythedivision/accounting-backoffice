using System;
using Mapster;
using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Repositories;
using Accounting.BackOffice.Api.Models;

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

    public async Task<ClientListDto> CreateAsync(CreateClientDto clientDto)
    {
        var client = clientDto.Adapt<Client>();
        await _clientRepository.CreateAsync(client);
        return client.Adapt<ClientListDto>();
    }
}

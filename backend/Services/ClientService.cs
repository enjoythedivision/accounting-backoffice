using System;
using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Repositories;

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
    }
}

using Accounting.BackOffice.Api.Models;
using Accounting.BackOffice.Api.Repositories;

namespace Accounting.BackOffice.Api.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;

    public ClientService(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<List<Client>> GetAllAsync()
    {
        return await _clientRepository.GetAllAsync();
    }
}

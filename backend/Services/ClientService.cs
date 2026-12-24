using Accounting.BackOffice.Api.Models;
using Accounting.BackOffice.Api.Repositories;
using Accounting.BackOffice.Api.Requests;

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

    public async Task<Client?> GetByIdAsync(Guid id)
    {
        return await _clientRepository.GetByIdAsync(id);
    }

    public async Task<Client> CreateAsync(ClientRequest request)
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Phone = request.Phone,
            Email = request.Email,
            MonthlyFee = request.MonthlyFee,
            IsActive = true,
        };

        await _clientRepository.AddAsync(client);
        return client;
    }

    public async Task<bool> UpdateAsync(Guid id, ClientRequest request)
    {
        var client = new Client
        {
            FullName = request.FullName.Trim(),
            Phone = request.Phone,
            Email = request.Email,
            MonthlyFee = request.MonthlyFee,
        };

        return await _clientRepository.UpdateAsync(id, client);
    }

    public async Task<bool> ArchiveAsync(Guid id)
    {
        return await _clientRepository.ArchiveAsync(id);
    }
}

using Accounting.BackOffice.Models;

namespace Accounting.BackOffice.Repositories;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Client?> GetClientByIdAsync(Guid clientId, CancellationToken cancellationToken = default);
    Task AddAsync(Client client, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Client client, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid clientId, CancellationToken cancellationToken = default);
}

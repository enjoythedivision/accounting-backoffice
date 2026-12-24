using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Repositories;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();
    Task<Client?> GetByIdAsync(Guid id);
    Task AddAsync(Client client);
    Task<bool> UpdateAsync(Guid id, Client client);
    Task<bool> ArchiveAsync(Guid id);
}

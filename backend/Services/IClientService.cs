using Accounting.BackOffice.Api.Models;
using Accounting.BackOffice.Api.Requests;

namespace Accounting.BackOffice.Api.Services;

public interface IClientService
{
    Task<List<Client>> GetAllAsync();
    Task<Client?> GetByIdAsync(Guid id);
    Task<Client> CreateAsync(ClientRequest request);
    Task<bool> UpdateAsync(Guid id, ClientRequest request);
    Task<bool> ArchiveAsync(Guid id);
}

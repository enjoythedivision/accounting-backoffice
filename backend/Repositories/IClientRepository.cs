using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Repositories;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();
}

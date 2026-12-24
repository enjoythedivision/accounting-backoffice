using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Services;

public interface IClientService
{
    Task<List<Client>> GetAllAsync();
}

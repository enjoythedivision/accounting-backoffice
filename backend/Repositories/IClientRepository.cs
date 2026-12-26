using System;
using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Repositories;

public interface IClientRepository
{
    public Task<List<Client>> GetAllAsync(bool isActive);
}

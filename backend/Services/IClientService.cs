using System;
using Accounting.BackOffice.Api.DTOs;

namespace Accounting.BackOffice.Api.Services;

public interface IClientService
{
    public Task<List<ClientListDto>> GetAllAsync(bool isActive);
}

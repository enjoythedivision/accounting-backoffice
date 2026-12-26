using System;
using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Services;

public interface IClientService
{
    public Task<List<ClientListDto>> GetAllAsync(bool isActive);
    public Task<ClientListDto> CreateAsync(CreateClientDto client);
}

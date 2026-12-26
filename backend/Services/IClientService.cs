using System;
using System.Diagnostics.Eventing.Reader;
using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Services;

public interface IClientService
{
    public Task<List<ClientListDto>> GetAllAsync(bool isActive);
    public Task<ClientListDto?> GetByIdAsync(Guid id);
    public Task<ClientListDto> CreateAsync(CreateClientDto clientDto);
    public Task<bool> UpdateAsync(Guid id, UpdateClientDto clientDto);
}

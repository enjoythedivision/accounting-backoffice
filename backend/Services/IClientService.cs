using Accounting.BackOffice.Api.DTOs;

namespace Accounting.BackOffice.Api.Services;

public interface IClientService
{
    public Task<List<ClientListDto>> GetAllAsync(bool isActive);
    public Task<ClientListDto?> GetByIdAsync(Guid id);
    public Task<ClientListDto> CreateAsync(CreateClientDto clientDto);
    public Task<bool> UpdateAsync(Guid id, UpdateClientDto clientDto);
    public Task<bool> ArchiveAsync(Guid id);
}

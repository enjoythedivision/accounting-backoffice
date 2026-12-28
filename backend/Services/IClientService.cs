using Accounting.BackOffice.Api.DTOs;

namespace Accounting.BackOffice.Api.Services;

public interface IClientService
{
    public Task<List<ClientListDto>> GetAllAsync(bool isActive);
    public Task<ClientListDto?> GetByIdAsync(Guid id);
    public Task<ClientListDto> CreateAsync(CreateClientDto clientDto);
    public Task<bool> UpdateAsync(Guid id, UpdateClientDto clientDto);
    public Task<bool> ArchiveAsync(Guid id);

    public Task<List<NoteResponseDto>> GetNotesAsync(Guid clientId);
    public Task<NoteResponseDto?> AddNoteAsync(Guid clientId, CreateNoteDto noteDto);
    public Task<bool> DeleteNoteAsync(Guid clientId, int noteId);
}

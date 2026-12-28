using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Repositories;

public interface IClientRepository
{
    public Task<List<Client>> GetAllAsync(bool isActive);
    public Task<Client> CreateAsync(Client client);
    public Task<Client?> GetByIdAsync(Guid id);
    public Task SaveChangesAsync();
    public Task<List<Note>> GetNotesAsync(Guid clientId);
    public void AddNote(Note note);
    public Task<bool> DeleteNoteAsync(Guid clientId, int noteId);
}

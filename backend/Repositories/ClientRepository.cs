using System;
using Accounting.BackOffice.Api.Data;
using Accounting.BackOffice.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Accounting.BackOffice.Api.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;
    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task<List<Client>> GetAllAsync(bool isActive)
    {
        return await _context.Clients.Where(c => c.IsActive == isActive).AsNoTracking().ToListAsync();
    }

    public async Task<Client> CreateAsync(Client client)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        return client;
    }

    public async Task<Client?> GetByIdAsync(Guid id)
    {
        return await _context.Clients.FindAsync(id);
    }

    public Task<List<Note>> GetNotesAsync(Guid clientId)
    {
        return _context.Notes
            .AsNoTracking()
            .Where(note => note.ClientId == clientId)
            .OrderByDescending(note => note.CreatedAt)
            .ThenByDescending(note => note.Id)
            .ToListAsync();
    }

    public void AddNote(Note note)
    {
        _context.Notes.Add(note);
    }

    public async Task<bool> DeleteNoteAsync(Guid clientId, int noteId)
    {
        var note = await _context.Notes.SingleOrDefaultAsync(
            n => n.ClientId == clientId && n.Id == noteId);
        if (note is null) return false;

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}

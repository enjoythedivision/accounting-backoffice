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

    public async Task<List<Client>> GetAllAsync()
    {
        return await _context.Clients
            .AsNoTracking()
            .Where(client => client.IsActive)
            .OrderBy(client => client.FullName)
            .ToListAsync();
    }

    public async Task<Client?> GetByIdAsync(Guid id)
    {
        return await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(client => client.Id == id && client.IsActive);
    }

    public async Task AddAsync(Client client)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Guid id, Client client)
    {
        var existingClient = await _context.Clients
            .FirstOrDefaultAsync(item => item.Id == id && item.IsActive);
        if (existingClient is null) return false;

        existingClient.FullName = client.FullName;
        existingClient.Phone = client.Phone;
        existingClient.Email = client.Email;
        existingClient.MonthlyFee = client.MonthlyFee;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ArchiveAsync(Guid id)
    {
        var client = await _context.Clients
            .FirstOrDefaultAsync(item => item.Id == id && item.IsActive);
        if (client is null) return false;

        client.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}

using Accounting.BackOffice.Data;
using Accounting.BackOffice.Models;
using Microsoft.EntityFrameworkCore;

namespace Accounting.BackOffice.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly ApplicationDbContext _context;

    public ClientRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Client client, CancellationToken cancellationToken = default)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid clientId, CancellationToken cancellationToken = default)
    {
        var existingClient = await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);

        if (existingClient == null)
        {
            return false;
        }

        existingClient.IsActive = false;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<Client>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .Where(c => c.IsActive)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Client?> GetClientByIdAsync(Guid clientId, CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);
    }

    public async Task<bool> UpdateAsync(Client client, CancellationToken cancellationToken = default)
    {
        var clientToUpdate = await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == client.Id, cancellationToken);
        if (clientToUpdate == null)
        {
            return false;
        }

        clientToUpdate.FullName = client.FullName;
        clientToUpdate.Phone = client.Phone;
        clientToUpdate.Email = client.Email;
        clientToUpdate.MonthlyFee = client.MonthlyFee;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

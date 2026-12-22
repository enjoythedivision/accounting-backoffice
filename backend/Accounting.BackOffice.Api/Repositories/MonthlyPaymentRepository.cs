using Accounting.BackOffice.Data;
using Accounting.BackOffice.Models;
using Microsoft.EntityFrameworkCore;

namespace Accounting.BackOffice.Repositories;

public class MonthlyPaymentRepository : IMonthlyPaymentRepository
{
    private readonly ApplicationDbContext _context;
    public MonthlyPaymentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddMonthlyPaymentAsync(MonthlyPayment payment)
    {
        _context.MonthlyPayments.Add(payment);
        await _context.SaveChangesAsync();
    }

    public async Task<List<MonthlyPayment>> GetByClientAndYearAsync(Guid clientId, int year)
    {
        var result = await _context.MonthlyPayments.Where(p => p.ClientId == clientId && p.Year == year).ToListAsync();
        return result;
    }
}
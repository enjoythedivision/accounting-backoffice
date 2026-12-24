using Accounting.BackOffice.Api.Data;
using Accounting.BackOffice.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Accounting.BackOffice.Api.Repositories;

public class MonthlyPaymentRepository : IMonthlyPaymentRepository
{
    private readonly AppDbContext _context;

    public MonthlyPaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MonthlyPayment>> GetByYearAsync(int year)
    {
        return await _context.MonthlyPayments
            .AsNoTracking()
            .Include(payment => payment.Client)
            .Where(payment => payment.Year == year)
            .OrderBy(payment => payment.Client.FullName)
            .ThenBy(payment => payment.ClientId)
            .ThenBy(payment => payment.Month)
            .ToListAsync();
    }
}

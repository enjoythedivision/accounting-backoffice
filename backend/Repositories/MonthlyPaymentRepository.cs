using System;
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

    public async Task<MonthlyPayment?> GetByIdAsync(Guid paymentId)
    {
        return await _context.MonthlyPayments.FindAsync(paymentId);
    }

    public async Task<List<MonthlyPayment>> GetMonthlyPaymentsAsync(Guid clientId, int year)
    {
        return await _context.MonthlyPayments.Where(p => p.ClientId == clientId && p.Year == year)
            .AsNoTracking()
            .OrderBy(p=>p.Month)
            .ToListAsync();
    }

    public void AddRange(List<MonthlyPayment> payments)
    {
        _context.MonthlyPayments.AddRange(payments);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> BillingYearExistsAsync(int year)
    {
        return await _context.BillingYears.AnyAsync(y => y.Year == year);
    }

    public void AddBillingYear(BillingYear billingYear)
    {
        _context.BillingYears.Add(billingYear);
    }
}

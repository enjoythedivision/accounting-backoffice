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

    public async Task<MonthlyPayment?> GetByIdAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        return await _context.MonthlyPayments.FindAsync(new object?[] { paymentId }, cancellationToken);
    }

    public async Task<List<MonthlyPaymentAudit>> GetAuditAsync(
        Guid paymentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.MonthlyPaymentAudits
            .AsNoTracking()
            .Where(a => a.PaymentId == paymentId)
            .OrderByDescending(a => a.ChangedAtUtc)
            .ThenByDescending(a => a.Id)
            .ToListAsync(cancellationToken);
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

    public void AddAudit(MonthlyPaymentAudit audit)
    {
        _context.MonthlyPaymentAudits.Add(audit);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> BillingYearExistsAsync(int year)
    {
        return await _context.BillingYears.AnyAsync(y => y.Year == year);
    }

    public async Task<HashSet<(Guid ClientId, int Month)>> GetExistingMonthsAsync(int year)
    {
        var months = await _context.MonthlyPayments
            .Where(p => p.Year == year)
            .Select(p => new { p.ClientId, p.Month })
            .ToListAsync();
        return months.Select(p => (p.ClientId, p.Month)).ToHashSet();
    }

    public void AddBillingYear(BillingYear billingYear)
    {
        _context.BillingYears.Add(billingYear);
    }
}

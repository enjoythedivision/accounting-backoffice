using System;
using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Repositories;

public interface IMonthlyPaymentRepository
{
    public Task<List<MonthlyPayment>> GetMonthlyPaymentsAsync(Guid clientId, int year);
    public Task<MonthlyPayment?> GetByIdAsync(Guid paymentId, CancellationToken cancellationToken = default);
    public Task<List<MonthlyPaymentAudit>> GetAuditAsync(Guid paymentId, CancellationToken cancellationToken = default);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default);
    public void AddAudit(MonthlyPaymentAudit audit);
    public void AddRange(List<MonthlyPayment> payments);
    public Task<bool> BillingYearExistsAsync(int year);
    public Task<HashSet<(Guid ClientId, int Month)>> GetExistingMonthsAsync(int year);
    public void AddBillingYear(BillingYear billingYear);
}

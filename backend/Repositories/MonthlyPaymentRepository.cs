using System;
using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Repositories;

public class MonthlyPaymentRepository : IMonthlyPaymentRepository
{
    public Task<List<MonthlyPayment>> GetMonthlyPaymentsAsync(Guid clientId, int year)
    {
        throw new NotImplementedException();
    }

    public Task SaveChangesAsync()
    {
        throw new NotImplementedException();
    }
}

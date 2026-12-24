using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Repositories;

public interface IMonthlyPaymentRepository
{
    Task<List<MonthlyPayment>> GetByYearAsync(int year);
}

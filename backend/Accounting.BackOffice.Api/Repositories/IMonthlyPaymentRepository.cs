using Accounting.BackOffice.Models;
namespace Accounting.BackOffice.Repositories;

public interface IMonthlyPaymentRepository
{
    Task<List<MonthlyPayment>> GetByClientAndYearAsync(Guid clientId, int year);
    Task AddMonthlyPaymentAsync(MonthlyPayment payment);
}
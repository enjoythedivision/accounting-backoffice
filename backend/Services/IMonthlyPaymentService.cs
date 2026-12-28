using Accounting.BackOffice.Api.DTOs;

namespace Accounting.BackOffice.Api.Services;

public interface IMonthlyPaymentService
{
    public Task<List<MonthlyPaymentDto>> GetMonthlyPaymentsAsync(Guid clientId, int year);
    public Task<bool> TogglePaymentAsync(Guid paymentId);
    public Task EnsureYearAsync(int year);
}

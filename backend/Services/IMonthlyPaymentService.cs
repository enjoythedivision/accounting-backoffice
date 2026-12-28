using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Services;

public interface IMonthlyPaymentService
{
    public Task<List<MonthlyPaymentDto>> GetMonthlyPaymentsAsync(Guid clientId, int year);
    public Task<bool> TogglePaymentAsync(Guid paymentId);
    public Task EnsureYearAsync(int year);
    public void InitializeBilling(Client client, DateOnly registrationDate);
}

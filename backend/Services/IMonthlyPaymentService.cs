using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Services;

public interface IMonthlyPaymentService
{
    public Task<List<MonthlyPaymentDto>> GetMonthlyPaymentsAsync(Guid clientId, int year);
    public Task<List<MonthlyPaymentAuditDto>> GetAuditAsync(Guid paymentId, CancellationToken cancellationToken = default);
    public Task<bool> TogglePaymentAsync(
        Guid paymentId,
        string actorId,
        string actorEmail,
        CancellationToken cancellationToken = default);
    public Task EnsureYearAsync(int year);
    public void InitializeBilling(Client client, DateOnly registrationDate);
}

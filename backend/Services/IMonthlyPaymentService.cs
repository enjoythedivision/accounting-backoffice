using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Models;

namespace Accounting.BackOffice.Api.Services;

public enum PaymentUpdateResult { Saved, NotFound, Conflict }

public interface IMonthlyPaymentService
{
    public Task<List<MonthlyPaymentDto>> GetMonthlyPaymentsAsync(Guid clientId, int year);
    public Task<List<MonthlyPaymentAuditDto>> GetAuditAsync(Guid paymentId);
    public Task<PaymentUpdateResult> UpdatePaymentAsync(
        Guid paymentId,
        UpdatePaymentDto update,
        string actorId,
        string actorEmail);
    public Task EnsureCurrentYearAsync();
    public Task EnsureYearAsync(int year);
    public void InitializeBilling(Client client, DateOnly registrationDate);
    Task<List<MonthlyPaymentDto>> GetOverduePaymentsAsync();
}

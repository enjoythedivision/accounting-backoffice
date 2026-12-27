using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Repositories;
using Mapster;

namespace Accounting.BackOffice.Api.Services;

public class MonthlyPaymentService : IMonthlyPaymentService
{
    private readonly IMonthlyPaymentRepository _paymentRepository;
    public MonthlyPaymentService(IMonthlyPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }
    public async Task<List<MonthlyPaymentDto>> GetMonthlyPaymentsAsync(Guid clientId, int year)
    {
        var payments = await _paymentRepository.GetMonthlyPaymentsAsync(clientId, year);
        return payments.Adapt<List<MonthlyPaymentDto>>();
    }

    public Task<bool> TogglePaymentAsync(Guid paymentId)
    {
        throw new NotImplementedException();
    }
}

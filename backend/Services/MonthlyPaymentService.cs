using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Repositories;

namespace Accounting.BackOffice.Api.Services;

public class MonthlyPaymentService : IMonthlyPaymentService
{
    private readonly IMonthlyPaymentRepository _paymentRepository;

    public MonthlyPaymentService(IMonthlyPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<List<MonthlyPaymentDto>> GetByYearAsync(int year)
    {
        var payments = await _paymentRepository.GetByYearAsync(year);

        return payments.Select(payment => new MonthlyPaymentDto
        {
            Id = payment.Id,
            ClientId = payment.ClientId,
            ClientName = payment.Client.FullName,
            ClientIsActive = payment.Client.IsActive,
            Year = payment.Year,
            Month = payment.Month,
            Amount = payment.Amount,
            PaidAt = payment.PaidAt,
        }).ToList();
    }
}

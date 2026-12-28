using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Models;
using Accounting.BackOffice.Api.Repositories;
using Mapster;

namespace Accounting.BackOffice.Api.Services;

public class MonthlyPaymentService : IMonthlyPaymentService
{
    private readonly IMonthlyPaymentRepository _paymentRepository;
    readonly int firstBillingYear = 2027;
    private readonly IClientRepository _clientRepository;

    public MonthlyPaymentService(
        IMonthlyPaymentRepository paymentRepository,
        IClientRepository clientRepository)
    {
        _paymentRepository = paymentRepository;
        _clientRepository = clientRepository;
    }
    public async Task<List<MonthlyPaymentDto>> GetMonthlyPaymentsAsync(Guid clientId, int year)
    {
        var payments = await _paymentRepository.GetMonthlyPaymentsAsync(clientId, year);
        return payments.Adapt<List<MonthlyPaymentDto>>();
    }

    public async Task<bool> TogglePaymentAsync(Guid paymentId)
    {
        var payment = await _paymentRepository.GetByIdAsync(paymentId);
        if (payment is null) return false;
        payment.PaidAt = payment.PaidAt is null ? DateTime.UtcNow : null;
        await _paymentRepository.SaveChangesAsync();
        return true;
    }

    public void InitializeBilling(Client client, DateOnly registrationDate)
    {
        client.BillingStartDate = registrationDate.Year < firstBillingYear
            ? new DateOnly(firstBillingYear, 1, 1)
            : new DateOnly(registrationDate.Year, registrationDate.Month, 1);

        client.MonthlyPayments = GenerateMonthlyPayments(client, registrationDate.Year);
    }

    private List<MonthlyPayment> GenerateMonthlyPayments(Client client, int year)
    {
        List<MonthlyPayment> payments = new();
        if (!client.IsActive || year < client.BillingStartDate.Year || year < firstBillingYear) return payments;
        int startMonth = year == client.BillingStartDate.Year ? client.BillingStartDate.Month : 1;
        for (int month = startMonth; month <= 12; month++)
        {
            payments.Add(new MonthlyPayment
            {
                ClientId = client.Id,
                Year = year,
                Month = month,
                Amount = client.MonthlyFee,
                PaidAt = null
            });
        }
        return payments;
    }

    public async Task EnsureYearAsync(int year)
    {
        if (year < firstBillingYear) return;

        var yearExists = await _paymentRepository.BillingYearExistsAsync(year);
        if (yearExists) return;

        var clients = await _clientRepository.GetAllAsync(true);

        List<MonthlyPayment> payments = new();

        foreach (var client in clients)
        {
            var existing = await _paymentRepository.GetMonthlyPaymentsAsync(client.Id, year);
            var existingMonths = existing.Select(p => p.Month).ToHashSet();
            var missing = GenerateMonthlyPayments(client, year)
                .Where(p => !existingMonths.Contains(p.Month));
            payments.AddRange(missing);
        }

        _paymentRepository.AddRange(payments);
        _paymentRepository.AddBillingYear(new BillingYear
        {
            Year = year,
            CreatedAt = DateTime.UtcNow
        });

        await _paymentRepository.SaveChangesAsync();
    }
}

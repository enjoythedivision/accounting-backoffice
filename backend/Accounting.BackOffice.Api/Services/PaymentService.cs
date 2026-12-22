using Accounting.BackOffice.Models;
using Accounting.BackOffice.Repositories;

namespace Accounting.BackOffice.Services;

public class PaymentService
{
    private readonly IMonthlyPaymentRepository _paymentRepository;
    private readonly IClientRepository _clientRepository;


    public PaymentService(IMonthlyPaymentRepository paymentRepository, IClientRepository clientRepository)
    {
        _paymentRepository = paymentRepository;
        _clientRepository = clientRepository;
    }

    public async Task CreateMonthlyPaymentsForAllClientsAsync(int year, int month)
    {
        var clients = await _clientRepository.GetAllAsync();

        foreach (var client in clients)
        {
            await CreateMonthlyPaymentAsync(client, year, month);
        }
    }
    
    public async Task CreateMonthlyPaymentAsync(Client client, int year, int month)
    {
        if (!client.IsActive) return;
        var payments = await _paymentRepository.GetByClientAndYearAsync(client.Id, year);
        var paymentExists = payments.Any(p => p.Month == month);
        if (paymentExists) return;
        var payment = new MonthlyPayment
        {
            ClientId = client.Id,
            Year = year,
            Month = month,
            Amount = client.MonthlyFee,
            PaidAt = null
        };

        await _paymentRepository.AddMonthlyPaymentAsync(payment);
    }
}
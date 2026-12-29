using Accounting.BackOffice.Api.DTOs;
using Accounting.BackOffice.Api.Models;
using Accounting.BackOffice.Api.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;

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

    public async Task<List<MonthlyPaymentAuditDto>> GetAuditAsync(
        Guid paymentId,
        CancellationToken cancellationToken = default)
    {
        var audit = await _paymentRepository.GetAuditAsync(paymentId, cancellationToken);
        return audit.Select(entry => new MonthlyPaymentAuditDto(
            entry.Id,
            entry.Year,
            entry.Month,
            entry.Amount,
            AsUtc(entry.PreviousPaidAt),
            AsUtc(entry.NewPaidAt),
            entry.ActorEmail,
            AsUtc(entry.ChangedAtUtc))).ToList();
    }

    public async Task<PaymentUpdateResult> UpdatePaymentAsync(
        Guid paymentId,
        UpdatePaymentDto update,
        string actorId,
        string actorEmail,
        CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByIdAsync(paymentId, cancellationToken);
        if (payment is null) return PaymentUpdateResult.NotFound;
        if (!payment.RowVersion.SequenceEqual(update.RowVersion))
            return PaymentUpdateResult.Conflict;
        if (payment.PaidAt.HasValue == update.IsPaid)
            return PaymentUpdateResult.Saved;
        var previousPaidAt = payment.PaidAt;
        var changedAt = DateTime.UtcNow;
        payment.PaidAt = update.IsPaid ? changedAt : null;
        _paymentRepository.AddAudit(new MonthlyPaymentAudit
        {
            PaymentId = payment.Id,
            ClientId = payment.ClientId,
            Year = payment.Year,
            Month = payment.Month,
            Amount = payment.Amount,
            PreviousPaidAt = previousPaidAt,
            NewPaidAt = payment.PaidAt,
            ActorId = actorId,
            ActorEmail = actorEmail,
            ChangedAtUtc = changedAt
        });
        try
        {
            await _paymentRepository.SaveChangesAsync(cancellationToken);
            return PaymentUpdateResult.Saved;
        }
        catch (DbUpdateConcurrencyException)
        {
            return PaymentUpdateResult.Conflict;
        }
    }

    private static DateTimeOffset? AsUtc(DateTime? value)
    {
        return value.HasValue ? AsUtc(value.Value) : null;
    }

    private static DateTimeOffset AsUtc(DateTime value)
    {
        return new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc));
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

        // A year marker may exist even if a month is missing.
        var yearExists = await _paymentRepository.BillingYearExistsAsync(year);
        var clients = await _clientRepository.GetAllAsync(true);
        var existing = await _paymentRepository.GetExistingMonthsAsync(year);
        List<MonthlyPayment> payments = new();

        foreach (var client in clients)
        {
            var missing = GenerateMonthlyPayments(client, year)
                .Where(p => !existing.Contains((client.Id, p.Month)));
            payments.AddRange(missing);
        }

        if (yearExists && payments.Count == 0) return;

        _paymentRepository.AddRange(payments);
        if (!yearExists)
        {
            _paymentRepository.AddBillingYear(new BillingYear
            {
                Year = year,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _paymentRepository.SaveChangesAsync();
    }
}

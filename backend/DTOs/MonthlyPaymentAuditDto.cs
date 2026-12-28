namespace Accounting.BackOffice.Api.DTOs;

/// <summary>Records who changed a monthly payment and its previous and current state.</summary>
public sealed record MonthlyPaymentAuditDto(
    long Id,
    int Year,
    int Month,
    int Amount,
    DateTimeOffset? PreviousPaidAt,
    DateTimeOffset? NewPaidAt,
    string ActorEmail,
    DateTimeOffset ChangedAtUtc);

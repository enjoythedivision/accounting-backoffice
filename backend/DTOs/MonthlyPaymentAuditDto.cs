namespace Accounting.BackOffice.Api.DTOs;

/// <summary>Records who changed a monthly payment and its previous and current state.</summary>
public sealed record MonthlyPaymentAuditDto(
    long Id,
    bool IsPaid,
    string ActorEmail,
    DateTimeOffset ChangedAtUtc);

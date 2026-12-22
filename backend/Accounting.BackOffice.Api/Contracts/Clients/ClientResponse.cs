namespace Accounting.BackOffice.Contracts.Clients;

public sealed record ClientResponse(
    Guid Id,
    string FullName,
    string? Phone,
    string? Email,
    decimal MonthlyFee,
    bool IsActive);

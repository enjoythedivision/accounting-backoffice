namespace Accounting.BackOffice.Responses;

public sealed record ClientResponse(
    Guid Id,
    string FullName,
    string? Phone,
    string? Email,
    decimal MonthlyFee,
    bool IsActive);

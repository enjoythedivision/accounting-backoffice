using System.ComponentModel.DataAnnotations;

namespace Accounting.BackOffice.Contracts.Clients;

public sealed record ClientRequest(
    [property: Required, StringLength(200)] string FullName,
    [property: Phone, StringLength(30)] string? Phone,
    [property: EmailAddress, StringLength(254)] string? Email,
    [property: Range(0.01, 9999)] decimal MonthlyFee);

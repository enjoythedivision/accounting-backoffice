using System.ComponentModel.DataAnnotations;

namespace Accounting.BackOffice.Requests;

public sealed class ClientRequest
{
    [Required, StringLength(200)]
    public string FullName { get; init; } = string.Empty;

    [Phone, StringLength(30)]
    public string? Phone { get; init; }

    [EmailAddress, StringLength(254)]
    public string? Email { get; init; }

    [Range(0.01, 9999)]
    public decimal MonthlyFee { get; init; }
}

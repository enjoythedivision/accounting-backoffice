using System.ComponentModel.DataAnnotations;

namespace Accounting.BackOffice.Api.Requests;

public class ClientRequest
{
    [Required, StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    public string? Phone { get; set; }

    [EmailAddress, StringLength(254)]
    public string? Email { get; set; }

    [Range(typeof(decimal), "0.01", "9999")]
    public decimal MonthlyFee { get; set; }
}

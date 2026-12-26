using System.ComponentModel.DataAnnotations;

namespace Accounting.BackOffice.Api.DTOs;

public class CreateClientDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [Range(1,999)]
    public int MonthlyFee { get; set; }
    public DateOnly BillingStartDate { get; set; }
}

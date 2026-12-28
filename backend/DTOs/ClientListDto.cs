namespace Accounting.BackOffice.Api.DTOs;

public class ClientListDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public int MonthlyFee { get; set; }
    public DateOnly BillingStartDate { get; set; }
    public bool IsActive { get; set; }
}

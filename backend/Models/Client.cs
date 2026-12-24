namespace Accounting.BackOffice.Api.Models;

public class Client
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public decimal MonthlyFee { get; set; }
    public bool IsActive { get; set; }
}
namespace Accounting.BackOffice.Api.Models;

public class Client
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public int MonthlyFee { get; set; }
    public DateOnly BillingStartDate { get; set; }
    public List<MonthlyPayment> MonthlyPayments { get; set; } = new List<MonthlyPayment>();
    public List<Note> Notes { get; set; } = new();
    public bool IsActive { get; set; } = true;
}

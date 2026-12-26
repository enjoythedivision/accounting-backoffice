namespace Accounting.BackOffice.Api.Models;

public class MonthlyPayment
{
    public Guid Id { get; set; }
    public Client Client { get; set; } = null!;
    public Guid ClientId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public int Amount { get; set; }
    public DateTime? PaidAt { get; set; }
}

namespace Accounting.BackOffice.Api.DTOs;

public class MonthlyPaymentDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public bool ClientIsActive { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Amount { get; set; }
    public DateTime? PaidAt { get; set; }
}

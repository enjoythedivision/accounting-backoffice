namespace Accounting.BackOffice.Api.DTOs;
public class MonthlyPaymentDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public int Amount { get; set; }
    public DateTime? PaidAt { get; set; }
    public byte[] RowVersion { get; set; } = null!;
}

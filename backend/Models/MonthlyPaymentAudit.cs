namespace Accounting.BackOffice.Api.Models;

public sealed class MonthlyPaymentAudit
{
    public long Id { get; set; }
    public Guid PaymentId { get; set; }
    public Guid ClientId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public int Amount { get; set; }
    public DateTime? PreviousPaidAt { get; set; }
    public DateTime? NewPaidAt { get; set; }
    public string ActorId { get; set; } = string.Empty;
    public string ActorEmail { get; set; } = string.Empty;
    public DateTime ChangedAtUtc { get; set; }
}

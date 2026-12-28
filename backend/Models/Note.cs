namespace Accounting.BackOffice.Api.Models;

public class Note
{
    public int Id { get; set; }
    public Client Client { get; set; } = null!;
    public Guid ClientId { get; set; }
    public required string Content { get; set; }
    public DateOnly CreatedAt { get; set; }
}

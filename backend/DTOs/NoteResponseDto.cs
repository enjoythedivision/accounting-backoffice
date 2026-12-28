namespace Accounting.BackOffice.Api.DTOs;

public class NoteResponseDto
{
    public int Id { get; set; }
    public required string Content { get; set; }
    public DateOnly CreatedAt { get; set; }
}

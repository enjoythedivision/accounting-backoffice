using System.ComponentModel.DataAnnotations;

namespace Accounting.BackOffice.Api.DTOs;

public class CreateNoteDto
{
    [Required]
    public required string Content { get; set; }
}

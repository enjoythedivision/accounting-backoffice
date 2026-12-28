using System.ComponentModel.DataAnnotations;

namespace Accounting.BackOffice.Api.DTOs;

public class LoginDto
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }
}

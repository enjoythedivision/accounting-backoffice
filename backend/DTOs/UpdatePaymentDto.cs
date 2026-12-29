using System.ComponentModel.DataAnnotations;

namespace Accounting.BackOffice.Api.DTOs;

public class UpdatePaymentDto
{
    public required bool IsPaid { get; init; }

    [Required, MinLength(8), MaxLength(8)]
    public required byte[] RowVersion { get; init; }
}

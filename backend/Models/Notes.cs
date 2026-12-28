using System;
using System.ComponentModel.DataAnnotations;

namespace Accounting.BackOffice.Api.Models;

public class Notes
{
    public int Id { get; set; }
    public required Client Client { get; set; }
    public int ClientId { get; set; }
    public required string Note {get ; set; }
    public DateOnly CreatedAt { get; set; }
}
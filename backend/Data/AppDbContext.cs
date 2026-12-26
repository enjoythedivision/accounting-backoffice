using Microsoft.EntityFrameworkCore;
using Accounting.BackOffice.Api.Models;
namespace Accounting.BackOffice.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients { get; set; }
    public DbSet<MonthlyPayment> MonthlyPayments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MonthlyPayment>()
            .HasIndex(p => new {p.ClientId, p.Year, p.Month})
            .IsUnique();
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Accounting.BackOffice.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace Accounting.BackOffice.Api.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>, IDataProtectionKeyContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Note> Notes { get; set; }
    public DbSet<MonthlyPayment> MonthlyPayments { get; set; }
    public DbSet<MonthlyPaymentAudit> MonthlyPaymentAudits { get; set; }
    public DbSet<BillingYear> BillingYears { get; set; }
    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MonthlyPayment>()
            .HasIndex(p => new { p.ClientId, p.Year, p.Month })
            .IsUnique();

        modelBuilder.Entity<MonthlyPaymentAudit>()
            .HasIndex(a => new { a.PaymentId, a.ChangedAtUtc });

        modelBuilder.Entity<MonthlyPaymentAudit>()
            .Property(a => a.ActorId)
            .HasMaxLength(450)
            .IsRequired();

        modelBuilder.Entity<MonthlyPaymentAudit>()
            .Property(a => a.ActorEmail)
            .HasMaxLength(256)
            .IsRequired();

        modelBuilder.Entity<Client>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_Client_MonthlyFee",
                "[MonthlyFee] BETWEEN 1 AND 999"
            ));

        modelBuilder.Entity<MonthlyPayment>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_MonthlyPayment_Amount",
                "[Amount] BETWEEN 1 AND 999"
            ));

        modelBuilder.Entity<MonthlyPayment>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_MonthlyPayment_Month",
                "[Month] BETWEEN 1 AND 12"
            ));

        modelBuilder.Entity<BillingYear>()
            .HasKey(y => y.Year);

        modelBuilder.Entity<BillingYear>()
            .Property(y => y.Year)
            .ValueGeneratedNever();
    }
}

using Microsoft.EntityFrameworkCore;
using NiagaLedger.Api.Models;

namespace NiagaLedger.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<JournalLine> JournalLines => Set<JournalLine>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AccountingPeriod> AccountingPeriods => Set<AccountingPeriod>();
    public DbSet<NumberSequence> NumberSequences => Set<NumberSequence>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configuration)
    {
        configuration.Properties<decimal>().HavePrecision(18, 2);

        // Enums as text: readable in SQL and safe when the enum order changes
        configuration.Properties<AccountType>().HaveConversion<string>().HaveMaxLength(20);
        configuration.Properties<PartnerType>().HaveConversion<string>().HaveMaxLength(20);
        configuration.Properties<InvoiceType>().HaveConversion<string>().HaveMaxLength(20);
        configuration.Properties<JournalSource>().HaveConversion<string>().HaveMaxLength(20);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Financial data is never removed by a cascade
        foreach (var key in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            key.DeleteBehavior = DeleteBehavior.Restrict;

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username).HasMaxLength(100);
            entity.Property(u => u.FullName).HasMaxLength(150);
            entity.Property(u => u.Role).HasMaxLength(30);
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.Property(a => a.Code).HasMaxLength(10);
            entity.Property(a => a.Name).HasMaxLength(100);
            entity.HasIndex(a => a.Code).IsUnique();
        });

        modelBuilder.Entity<JournalEntry>(entity =>
        {
            entity.Property(j => j.Number).HasMaxLength(30);
            entity.Property(j => j.Description).HasMaxLength(250);
            entity.HasIndex(j => j.Number).IsUnique();
            entity.HasIndex(j => j.RequestId).IsUnique();
            entity.HasIndex(j => j.ReversalOfId).IsUnique();
            entity.HasIndex(j => j.Date);
        });

        // The last line of defence, also against SQL that does not go through the API
        modelBuilder.Entity<JournalLine>().ToTable(table => table.HasCheckConstraint(
            "CK_JournalLines_OneSide",
            """("Debit" > 0 AND "Credit" = 0) OR ("Credit" > 0 AND "Debit" = 0)"""));

        modelBuilder.Entity<Partner>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(150);
            entity.Property(p => p.Phone).HasMaxLength(30);
            entity.HasIndex(p => new { p.Type, p.Name }).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Code).HasMaxLength(30);
            entity.Property(p => p.Name).HasMaxLength(150);
            entity.HasIndex(p => p.Code).IsUnique();
            entity.ToTable(table => table.HasCheckConstraint(
                "CK_Products_Stock", """("StockQuantity" >= 0 AND "StockValue" >= 0)"""));
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.Property(i => i.Number).HasMaxLength(30);
            entity.HasIndex(i => i.Number).IsUnique();
            entity.HasIndex(i => new { i.Type, i.Date });
            entity.ToTable(table => table.HasCheckConstraint(
                "CK_Invoices_Paid", """("PaidAmount" >= 0 AND "PaidAmount" <= "Total")"""));
        });

        modelBuilder.Entity<AccountingPeriod>().HasIndex(p => new { p.Year, p.Month }).IsUnique();

        modelBuilder.Entity<NumberSequence>(entity =>
        {
            entity.HasKey(s => s.Prefix);
            entity.Property(s => s.Prefix).HasMaxLength(20);
        });
    }
}

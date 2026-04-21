using BankAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankAPI.Data;

public class BankDbContext : DbContext
{
    public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<LoanPayment> LoanPayments => Set<LoanPayment>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<VerificationCode> VerificationCodes => Set<VerificationCode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User: unique TC Kimlik No and Phone
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.TCKimlikNo).IsUnique();
            entity.HasIndex(u => u.Phone).IsUnique();
        });

        // Account: unique IBAN and AccountNumber
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasIndex(a => a.IBAN).IsUnique();
            entity.HasIndex(a => a.AccountNumber).IsUnique();
            entity.HasOne(a => a.User)
                  .WithMany(u => u.Accounts)
                  .HasForeignKey(a => a.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Transaction
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasOne(t => t.Account)
                  .WithMany(a => a.Transactions)
                  .HasForeignKey(t => t.AccountId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Loan
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasOne(l => l.User)
                  .WithMany(u => u.Loans)
                  .HasForeignKey(l => l.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // LoanPayment
        modelBuilder.Entity<LoanPayment>(entity =>
        {
            entity.HasOne(lp => lp.Loan)
                  .WithMany(l => l.LoanPayments)
                  .HasForeignKey(lp => lp.LoanId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Card
        modelBuilder.Entity<Card>(entity =>
        {
            entity.HasIndex(c => c.CardNumber).IsUnique();
            entity.HasOne(c => c.Account)
                  .WithMany(a => a.Cards)
                  .HasForeignKey(c => c.AccountId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // VerificationCode
        modelBuilder.Entity<VerificationCode>(entity =>
        {
            entity.HasOne(v => v.User)
                  .WithMany(u => u.VerificationCodes)
                  .HasForeignKey(v => v.UserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
    }
}

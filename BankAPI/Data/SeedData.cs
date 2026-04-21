using BankAPI.Entities;
using BankAPI.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BankAPI.Data;

// Seeds the database with initial demo data for testing and presentations.
// Admin/user passwords can be overridden via configuration:
//   Seed:AdminPassword  (env var Seed__AdminPassword)
//   Seed:UserPassword   (env var Seed__UserPassword)
public static class SeedData
{
    private const string DefaultAdminPassword = "Admin123!";
    private const string DefaultUserPassword = "User123!";

    public static async Task Initialize(
        BankDbContext db,
        IConfiguration? config = null,
        ILogger? logger = null,
        bool isProduction = false)
    {
        // Only seed if database is empty
        if (db.Users.Any()) return;

        var adminPassword = config?["Seed:AdminPassword"] ?? DefaultAdminPassword;
        var userPassword = config?["Seed:UserPassword"] ?? DefaultUserPassword;

        if (isProduction && (adminPassword == DefaultAdminPassword || userPassword == DefaultUserPassword))
        {
            logger?.LogWarning(
                "SeedData is using default demo passwords in Production. " +
                "Set Seed__AdminPassword and Seed__UserPassword env vars, " +
                "or remove SeedData.Initialize from Program.cs before a real deployment.");
        }

        // Create admin user
        var admin = new User
        {
            TCKimlikNo = "11111111111",
            FirstName = "Admin",
            LastName = "User",
            Email = "admin@bankapp.com",
            Phone = "05001112233",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
            Role = "Admin",
            IsPhoneVerified = true
        };

        // Create demo user
        var demoUser = new User
        {
            TCKimlikNo = "12345678901",
            FirstName = "Ahmet",
            LastName = "Yilmaz",
            Email = "ahmet@email.com",
            Phone = "05301234567",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(userPassword),
            Role = "User",
            IsPhoneVerified = true
        };

        db.Users.AddRange(admin, demoUser);
        await db.SaveChangesAsync();

        // Create accounts for demo user
        var tryAccount = new Account
        {
            UserId = demoUser.Id,
            AccountNumber = IbanGenerator.GenerateAccountNumber(),
            IBAN = IbanGenerator.GenerateIBAN(),
            Balance = 15000.00m,
            Currency = "TRY"
        };

        var usdAccount = new Account
        {
            UserId = demoUser.Id,
            AccountNumber = IbanGenerator.GenerateAccountNumber(),
            IBAN = IbanGenerator.GenerateIBAN(),
            Balance = 500.00m,
            Currency = "USD"
        };

        // Create an account for admin too (for testing transfers)
        var adminAccount = new Account
        {
            UserId = admin.Id,
            AccountNumber = IbanGenerator.GenerateAccountNumber(),
            IBAN = IbanGenerator.GenerateIBAN(),
            Balance = 100000.00m,
            Currency = "TRY"
        };

        db.Accounts.AddRange(tryAccount, usdAccount, adminAccount);
        await db.SaveChangesAsync();

        // Create cards
        var debitCard = new Card
        {
            AccountId = tryAccount.Id,
            CardNumber = IbanGenerator.GenerateCardNumber(),
            CardHolderName = "AHMET YILMAZ",
            ExpiryDate = DateTime.UtcNow.AddYears(4),
            CVV = IbanGenerator.GenerateCVV(),
            CardType = "Debit",
            IsActive = true
        };

        var creditCard = new Card
        {
            AccountId = tryAccount.Id,
            CardNumber = IbanGenerator.GenerateCardNumber(),
            CardHolderName = "AHMET YILMAZ",
            ExpiryDate = DateTime.UtcNow.AddYears(3),
            CVV = IbanGenerator.GenerateCVV(),
            CardType = "Credit",
            IsActive = true,
            CreditLimit = 25000.00m,
            CurrentDebt = 3450.75m
        };

        db.Cards.AddRange(debitCard, creditCard);

        // Create some sample transactions
        var transactions = new List<Transaction>
        {
            new() { AccountId = tryAccount.Id, Type = "Deposit", Amount = 20000, Description = "Salary deposit", CreatedAt = DateTime.UtcNow.AddDays(-30) },
            new() { AccountId = tryAccount.Id, Type = "Withdrawal", Amount = 2000, Description = "ATM withdrawal", CreatedAt = DateTime.UtcNow.AddDays(-25) },
            new() { AccountId = tryAccount.Id, Type = "TransferOut", Amount = 1500, Description = "Rent payment", RelatedIBAN = "TR1234567890123456", CreatedAt = DateTime.UtcNow.AddDays(-20) },
            new() { AccountId = tryAccount.Id, Type = "Deposit", Amount = 500, Description = "Freelance income", CreatedAt = DateTime.UtcNow.AddDays(-15) },
            new() { AccountId = tryAccount.Id, Type = "TransferOut", Amount = 750, Description = "Utility bills", RelatedIBAN = "TR9876543210123456", CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new() { AccountId = tryAccount.Id, Type = "Deposit", Amount = 3000, Description = "Bonus payment", CreatedAt = DateTime.UtcNow.AddDays(-5) },
            new() { AccountId = tryAccount.Id, Type = "Withdrawal", Amount = 250, Description = "Shopping", CreatedAt = DateTime.UtcNow.AddDays(-2) }
        };

        db.Transactions.AddRange(transactions);

        // Create a sample active loan
        var loan = new Loan
        {
            UserId = demoUser.Id,
            LoanType = "Personal",
            Amount = 10000,
            InterestRate = 2.99m,
            TermMonths = 12,
            MonthlyPayment = 879.92m,
            TotalPayment = 10559.04m,
            RemainingAmount = 7039.36m,
            PaidInstallments = 4,
            Status = "Active",
            ApprovedAt = DateTime.UtcNow.AddMonths(-4)
        };

        db.Loans.Add(loan);
        await db.SaveChangesAsync();

        // Add loan payments for the demo loan
        for (int i = 1; i <= 4; i++)
        {
            db.LoanPayments.Add(new LoanPayment
            {
                LoanId = loan.Id,
                Amount = 879.92m,
                InstallmentNumber = i,
                PaymentDate = DateTime.UtcNow.AddMonths(-4 + i)
            });
        }

        // Add a phone verification record for demo user (so they look verified)
        db.VerificationCodes.Add(new VerificationCode
        {
            UserId = demoUser.Id,
            Phone = demoUser.Phone,
            Code = "123456",
            Purpose = "Registration",
            IsUsed = true,
            ExpiresAt = DateTime.UtcNow.AddMinutes(-1)
        });

        await db.SaveChangesAsync();
    }
}
